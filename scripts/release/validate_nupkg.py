#!/usr/bin/env python3
"""Validate selected font packages and their exact original font payloads."""
from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
import re
import sys
import zipfile
from xml.etree import ElementTree as ET

from font_manifest import validate_source_manifest
from resolve_release_version import ROOT, SHARED_ID, package_version, read_packages, read_repository_version, version_key

FRAMEWORKS = ("net8.0", "net10.0", "net11.0")
PACKAGE_ID = re.compile(r"AtomUI\.Fonts\.[A-Z][A-Za-z0-9]*")


def validate_package(path, expected_version, expected_commit=None):
    path = Path(path)
    version_key(expected_version)
    package = next((entry for entry in read_packages() if path.name == f'{entry["id"]}.{expected_version}.nupkg'), None)
    if package is None:
        raise ValueError("Unexpected font package identity or filename")
    package_id = package["id"]
    if not PACKAGE_ID.fullmatch(package_id):
        raise ValueError(f"Font package ID must follow AtomUI.Fonts.<Family>: {package_id}")
    repository_versions = read_repository_version()
    avalonia = repository_versions["avaloniaVersion"]
    project = (ROOT / package["project"]).parent
    project_docs = ["README.nuget.md"]
    payloads = []
    license_file = "LICENSE"
    expected_dependencies = {"Avalonia": avalonia}
    if package.get("requiresShared"):
        expected_dependencies[SHARED_ID] = repository_versions["sharedVersion"]
    if package_id != SHARED_ID:
        manifest, payloads = validate_source_manifest(ROOT / package["manifest"])
        project_docs.extend([manifest["license"], "PACKAGE-LICENSE.txt", "font-manifest.json"])
        license_file = "PACKAGE-LICENSE.txt"
    required = {f"{package_id}.nuspec", "LICENSE", "logo.png", "_rels/.rels", "[Content_Types].xml", *project_docs}
    required.update(f"lib/{tfm}/{package_id}.dll" for tfm in FRAMEWORKS)
    required.update(f"lib/{tfm}/{package_id}.xml" for tfm in FRAMEWORKS)
    with zipfile.ZipFile(path) as archive:
        names = archive.namelist()
        if len(set(names)) != len(names):
            raise ValueError("Duplicate archive entries")
        if not required <= set(names):
            raise ValueError(f"Missing package files: {sorted(required.difference(names))}")
        for name in names:
            if name in required or name == ".signature.p7s":
                continue
            if re.fullmatch(r"package/services/metadata/core-properties/(?:[0-9a-f]+|nuget)\.psmdcp", name):
                continue
            raise ValueError(f"Unexpected package entry: {name}")
        if archive.testzip() is not None:
            raise ValueError("Corrupt package")
        for name in project_docs:
            if archive.read(name) != (project / name).read_bytes():
                raise ValueError(f"Packaged document differs from source: {name}")
        if archive.read("LICENSE") != (ROOT / "LICENSE").read_bytes():
            raise ValueError("Wrapper license differs from source")
        if archive.read("logo.png") != (ROOT / "resources/logo.png").read_bytes():
            raise ValueError("Package logo differs from source")
        for tfm in FRAMEWORKS:
            assembly = archive.read(f"lib/{tfm}/{package_id}.dll")
            if not assembly.startswith(b"MZ"):
                raise ValueError(f"Invalid {tfm} assembly")
            if not all(payload in assembly for payload in payloads):
                raise ValueError(f"Original font bytes missing from {tfm} assembly")
        root = ET.fromstring(archive.read(f"{package_id}.nuspec"))
    for element in root.iter():
        element.tag = element.tag.rsplit("}", 1)[-1]
    metadata = root.find("metadata")
    if metadata is None or metadata.findtext("id") != package_id or metadata.findtext("version") != expected_version:
        raise ValueError("NuGet identity/version mismatch")
    for element in ("authors", "description", "tags"):
        if not (metadata.findtext(element) or "").strip():
            raise ValueError(f"Missing NuGet {element} metadata")
    for element, value in [("license", license_file), ("readme", "README.nuget.md"), ("icon", "logo.png")]:
        if metadata.findtext(element) != value:
            raise ValueError(f"Invalid NuGet {element} metadata")
    if metadata.find("license").get("type") != "file":
        raise ValueError("Package license must identify the bundled license file")
    groups = metadata.findall("dependencies/group")
    if sorted(group.get("targetFramework") for group in groups) != sorted(FRAMEWORKS):
        raise ValueError("Package must target net8.0, net10.0 and net11.0")
    for group in groups:
        dependencies = group.findall("dependency")
        actual = {dependency.get("id"): dependency.get("version") for dependency in dependencies}
        if len(dependencies) != len(expected_dependencies) or actual != expected_dependencies:
            raise ValueError(f"{package_id} dependency lower bounds must be exactly {expected_dependencies}")
    repository = metadata.find("repository")
    if repository is None or repository.get("type") != "git" or repository.get("url") != "https://github.com/AtomUI/AtomUI.Fonts":
        raise ValueError("Repository metadata is incorrect")
    commit = repository.get("commit", "")
    if expected_commit is not None and commit.lower() != expected_commit.lower():
        raise ValueError("Package source commit differs from the verified candidate")
    return {"packageId": package_id, "version": expected_version, "frameworks": list(FRAMEWORKS),
            "avaloniaVersion": avalonia, "dependencies": expected_dependencies, "repositoryCommit": commit,
            "sha256": hashlib.sha256(path.read_bytes()).hexdigest(), "file": path.name, "fontFiles": len(payloads)}


def validate_directory(directory, package_ids, version, commit=None):
    known = {entry["id"] for entry in read_packages()}
    if not package_ids or len(package_ids) != len(set(package_ids)) or not set(package_ids) <= known:
        raise ValueError("Select distinct known font package IDs")
    versions = {**read_repository_version(), "targetVersion": version}
    expected = {f"{package_id}.{package_version(package_id, versions)}.nupkg": package_version(package_id, versions)
                for package_id in package_ids}
    actual = {path.name for path in Path(directory).glob("*.nupkg")}
    if actual != set(expected):
        raise ValueError(f"Package set mismatch: expected {sorted(expected)}, found {sorted(actual)}")
    return [validate_package(Path(directory) / name, expected[name], commit) for name in sorted(expected)]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", nargs="?", type=Path)
    parser.add_argument("--packages", help="Comma-separated package IDs; defaults to all font packages")
    parser.add_argument("--expected-version", help="Expected version for all font families. Shared uses FontsSharedVersion.")
    parser.add_argument("--expected-commit")
    parser.add_argument("--sources-only", action="store_true")
    checksums = parser.add_mutually_exclusive_group()
    checksums.add_argument("--write-checksums", action="store_true")
    checksums.add_argument("--verify-checksums", action="store_true")
    args = parser.parse_args()
    try:
        packages = read_packages()
        ids = args.packages.split(",") if args.packages else [entry["id"] for entry in packages]
        if args.sources_only:
            for entry in packages:
                if "manifest" in entry:
                    validate_source_manifest(ROOT / entry["manifest"])
            print("Verified all font source metadata, file hashes and documentation")
            return 0
        if args.directory is None or args.expected_version is None:
            parser.error("directory and --expected-version are required for package validation")
        if args.expected_commit is not None and not re.fullmatch(r"[0-9a-fA-F]{40}", args.expected_commit):
            raise ValueError("Expected commit must be a full SHA")
        reports = validate_directory(args.directory, ids, args.expected_version, args.expected_commit)
        checksum_text = "".join(f'{report["sha256"]}  {report["file"]}\n' for report in reports)
        checksum_file = args.directory / "SHA256SUMS"
        if args.verify_checksums and checksum_file.read_text() != checksum_text:
            raise ValueError("Artifact checksum mismatch")
        if args.write_checksums:
            checksum_file.write_text(checksum_text)
        print(json.dumps(reports, indent=2))
        return 0
    except (OSError, ValueError, KeyError, TypeError, UnicodeError, zipfile.BadZipFile, ET.ParseError) as error:
        print(f"Package validation failed: {error}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())
