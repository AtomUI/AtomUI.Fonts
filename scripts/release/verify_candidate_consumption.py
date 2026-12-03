#!/usr/bin/env python3
"""Run the Avalonia consumer against restored candidate packages and record their hashes."""
from __future__ import annotations

import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
from xml.etree import ElementTree as ET

from resolve_release_version import ROOT, SHARED_ID, package_version, read_packages, read_repository_version
from validate_nupkg import FRAMEWORKS, validate_directory

REPORT = "consumer-verification.json"


def run(*args, cwd, env=None):
    subprocess.run(args, cwd=cwd, env=env, check=True)


def write_consumer(root, source, families, versions, local_ids):
    config = ET.Element("configuration")
    sources = ET.SubElement(config, "packageSources")
    ET.SubElement(sources, "clear")
    ET.SubElement(sources, "add", key="candidates", value=str(source))
    ET.SubElement(sources, "add", key="nuget.org", value="https://api.nuget.org/v3/index.json")
    mappings = ET.SubElement(config, "packageSourceMapping")
    local = ET.SubElement(mappings, "packageSource", key="candidates")
    for package_id in local_ids:
        ET.SubElement(local, "package", pattern=package_id)
    ET.SubElement(ET.SubElement(mappings, "packageSource", key="nuget.org"), "package", pattern="*")
    ET.ElementTree(config).write(root / "NuGet.Config", encoding="utf-8")

    project = ET.Element("Project", Sdk="Microsoft.NET.Sdk")
    properties = ET.SubElement(project, "PropertyGroup")
    for name, value in {"TargetFrameworks": ";".join(FRAMEWORKS), "OutputType": "Exe",
                        "Nullable": "enable", "ImplicitUsings": "enable"}.items():
        ET.SubElement(properties, name).text = value
    dependencies = ET.SubElement(project, "ItemGroup")
    for package in ("Avalonia.Headless", "Avalonia.Skia"):
        ET.SubElement(dependencies, "PackageReference", Include=package, Version=f'[{versions["avaloniaVersion"]}]')
    for family in families:
        package_id = family["id"]
        ET.SubElement(dependencies, "PackageReference", Include=package_id, Version=f"[{package_version(package_id, versions)}]")
    ET.ElementTree(project).write(root / "Probe.csproj", encoding="utf-8")

    imports = ["using Avalonia;", "using Avalonia.Headless;", "using Avalonia.Media;"]
    registrations = []
    probes = []
    for family in families:
        package_id = family["id"]
        name = package_id.rsplit(".", 1)[1]
        register = f"WithFont{name}"
        imports.append(f"using {package_id};")
        registrations.append(f"builder.{register}().{register}();")
        manifest = json.loads((ROOT / family["manifest"]).read_text(encoding="utf-8"))
        for face in manifest["faces"]:
            probes.append(f"Check({name}FontConstants.FontFamily, {name}FontConstants.FamilyName, "
                          f"FontStyle.{face['style']}, (FontWeight){face['weight']}, {family['probeCodePoint']});")
    program = "\n".join(imports + [
        "",
        "var builder = AppBuilder.Configure<Application>().UseSkia()",
        "    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });",
        *registrations,
        "builder.SetupWithoutStarting();",
        *probes,
        "",
        "static void Check(string uri, string expectedFamily, FontStyle style, FontWeight weight, int codePoint)",
        "{",
        "    if (!FontManager.Current.TryGetGlyphTypeface(new Typeface(uri, style, weight), out var face) ||",
        "        (string.IsNullOrEmpty(face.TypographicFamilyName) ? face.FamilyName : face.TypographicFamilyName) != expectedFamily ||",
        "        face.Style != style || face.Weight != weight ||",
        "        face.CharacterToGlyphMap.GetGlyph(codePoint) == 0)",
        "    {",
        "        throw new InvalidOperationException($\"Could not resolve U+{codePoint:X4} in {expectedFamily} {style} {(int)weight}.\");",
        "    }",
        "    Console.WriteLine($\"{expectedFamily} {style} {(int)weight} U+{codePoint:X4} resolved\");",
        "}",
    ])
    (root / "Program.cs").write_text(program + "\n", encoding="utf-8")


def verify_restored(root, cache, required, expected):
    libraries = json.loads((root / "obj/project.assets.json").read_text(encoding="utf-8"))["libraries"]
    restored = []
    for package_id, version in required.items():
        identity = f"{package_id}/{version}"
        library = libraries.get(identity)
        if library is None:
            raise ValueError(f"The consumer did not restore {identity}")
        nupkg = cache / library["path"] / f"{package_id.lower()}.{version}.nupkg"
        digest = hashlib.sha256(nupkg.read_bytes()).hexdigest()
        if package_id in expected and digest != expected[package_id]:
            raise ValueError(f"The restored bytes differ from the candidate for {identity}")
        restored.append({"packageId": package_id, "version": version, "sha256": digest})
    return restored


def verify_report(directory, candidates):
    report = json.loads((directory / REPORT).read_text(encoding="utf-8"))
    for mode in ("framework-dependent", "native-aot"):
        if report["runs"][mode] != list(FRAMEWORKS):
            raise ValueError(f"Missing {mode} consumer runs in the report")
        restored = {row["packageId"]: (row["version"], row["sha256"]) for row in report["restored"][mode]}
        for candidate in candidates:
            if restored.get(candidate["packageId"]) != (candidate["version"], candidate["sha256"]):
                raise ValueError(f"Consumer evidence does not match {candidate['file']} in {mode}")
    print("Consumer evidence matches the candidate package hashes")


def verify_candidates(directory, families, versions, candidates, rid):
    ids = {candidate["packageId"] for candidate in candidates}
    expected = {candidate["packageId"]: candidate["sha256"] for candidate in candidates}
    catalog = families
    families = [entry for entry in catalog if entry["id"] in ids]
    with tempfile.TemporaryDirectory(prefix="atomui-fonts-consumer-") as temp:
        root = Path(temp)
        source = root / "source"
        source.mkdir()
        for candidate in candidates:
            shutil.copyfile(directory / candidate["file"], source / candidate["file"])
        if SHARED_ID in ids and not any(entry.get("requiresShared") for entry in families):
            probe_family = next(entry for entry in catalog if entry.get("requiresShared"))
            run("dotnet", "pack", probe_family["project"], "-c", "Release", "--no-build", "--no-restore",
                "-o", str(source), cwd=ROOT)
            families.append(probe_family)
        local_ids = ids | {entry["id"] for entry in families}
        write_consumer(root, source, families, versions, sorted(local_ids))
        required = {entry["id"]: package_version(entry["id"], versions) for entry in families}
        if any(entry.get("requiresShared") for entry in families):
            required[SHARED_ID] = versions["sharedVersion"]

        shutil.copyfile(ROOT / "global.json", root / "global.json")
        cache = root / "packages"
        # Avalonia's telemetry collector can outlive the build and lock the temporary cache on Windows.
        env = {**os.environ, "NUGET_PACKAGES": str(cache), "AVALONIA_TELEMETRY_OPTOUT": "1"}
        report = {"rid": rid, "runs": {}, "restored": {}}
        for mode, options in (("framework-dependent", ("--self-contained", "false", "-p:UseAppHost=false")),
                              ("native-aot", ("-r", rid, "-p:PublishAot=true"))):
            restore_options = options[2:] if mode == "framework-dependent" else options
            run("dotnet", "restore", "--disable-build-servers", "--configfile", "NuGet.Config",
                *restore_options, cwd=root, env=env)
            report["restored"][mode] = verify_restored(root, cache, required, expected)
            report["runs"][mode] = []
            for framework in FRAMEWORKS:
                output = root / mode / framework
                run("dotnet", "publish", "--disable-build-servers", "--no-restore", "-c", "Release", "-f", framework,
                    "-o", str(output), *options, cwd=root, env=env)
                if mode == "native-aot":
                    executable = "Probe.exe" if rid.startswith("win-") else "Probe"
                    run(str(output / executable), cwd=output, env=env)
                else:
                    run("dotnet", str(output / "Probe.dll"), cwd=output, env=env)
                report["runs"][mode].append(framework)
        (directory / REPORT).write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    verify_report(directory, candidates)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path)
    parser.add_argument("--packages", required=True, help="Comma-separated candidate package IDs")
    action = parser.add_mutually_exclusive_group(required=True)
    action.add_argument("--rid", help="Runtime identifier of this host for NativeAOT")
    action.add_argument("--verify-report", action="store_true")
    args = parser.parse_args()
    versions = read_repository_version()
    candidates = validate_directory(args.directory, args.packages.split(","), versions["targetVersion"])
    if args.verify_report:
        verify_report(args.directory, candidates)
    else:
        families = [entry for entry in read_packages() if "manifest" in entry]
        verify_candidates(args.directory, families, versions, candidates, args.rid)


if __name__ == "__main__":
    main()
