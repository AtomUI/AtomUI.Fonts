#!/usr/bin/env python3
"""Resolve a font release: the repository's font version against the versions already published on NuGet."""
from __future__ import annotations

import argparse
import json
from pathlib import Path
import re
import sys
import time
import urllib.error
import urllib.request
from xml.etree import ElementTree as ET

ROOT = Path(__file__).resolve().parents[2]
FEED = "https://api.nuget.org/v3-flatcontainer"
SHARED_ID = "AtomUI.Fonts.Shared"
STABLE = re.compile(r"^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)$")
PRERELEASE = re.compile(r"^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)-[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*(?:\+[0-9A-Za-z.-]+)?$")


def read_packages():
    return json.loads((ROOT / "scripts/release/packages.json").read_text())["packages"]


def read_repository_version():
    """Read the family and shared package versions and the Avalonia lower bound."""
    props = ET.parse(ROOT / "build/Version.props").getroot()
    versions = {}
    for key, property_name in (("targetVersion", "FontsVersion"), ("sharedVersion", "FontsSharedVersion"),
                               ("avaloniaVersion", "AvaloniaVersion")):
        version = (props.findtext(f".//{property_name}") or "").strip()
        if not STABLE.fullmatch(version):
            raise ValueError(f"build/Version.props must declare {property_name} as a stable version")
        versions[key] = version
    return versions


def package_version(package_id, repository):
    return repository["sharedVersion" if package_id == SHARED_ID else "targetVersion"]


def fetch_json(url):
    try:
        with urllib.request.urlopen(url, timeout=30) as response:
            payload = json.load(response)
            if not isinstance(payload, dict) or not isinstance(payload.get("versions"), list):
                raise ValueError(f"Malformed successful version response: {url}")
            return payload
    except urllib.error.HTTPError as error:
        if error.code == 404:
            return None
        raise


def published_versions(payload, package_id):
    """Every published version of a font package. A missing index means the package was never published."""
    if payload is None:
        return []
    if not isinstance(payload, dict) or not isinstance(payload.get("versions"), list):
        raise ValueError(f"Invalid or missing version index: {package_id}")
    versions = []
    for value in payload["versions"]:
        if not isinstance(value, str):
            raise ValueError(f"Invalid version in {package_id}")
        if not STABLE.fullmatch(value) and not PRERELEASE.fullmatch(value):
            raise ValueError(f"Unsupported version in {package_id}: {value}")
        versions.append(value)
    return versions


def version_key(value):
    if not STABLE.fullmatch(value):
        raise ValueError(f"Expected stable three-part version: {value}")
    return tuple(map(int, value.split(".")))


def published_key(value):
    """Order published versions the way NuGet does far enough for a release: by version core, a prerelease below it."""
    core, _, prerelease = value.partition("-")
    return version_key(core), 0 if prerelease else 1


def package_blockers(entry):
    target = entry["targetVersion"]
    if entry["targetExists"] is True:
        return [f"Target {target} is already published"]

    blockers = list(entry["blockers"])
    latest = entry["currentVersion"]
    if latest is not None and published_key(latest) > published_key(target):
        blockers.append(f"NuGet version {latest} is already published above the repository version {target}")
    minimum = entry.get("minimumReleaseVersion")
    if minimum is not None and version_key(target) < version_key(minimum) and target != entry.get("releaseVersionException"):
        blockers.append(f"Public API changes require at least {minimum}; repository version is {target}")

    return blockers


def resolve_release(*, fetch_json=fetch_json, repository_version=None, selected_ids=None):
    try:
        packages = read_packages()
        known = {entry["id"] for entry in packages}
        if selected_ids is not None and (not selected_ids or len(selected_ids) != len(set(selected_ids)) or not set(selected_ids) <= known):
            raise ValueError("Selected package IDs must be distinct known font packages")
        repository = read_repository_version() if repository_version is None else repository_version
        for key in ("targetVersion", "sharedVersion", "avaloniaVersion"):
            version_key(repository[key])
        rows = []
        for entry in packages:
            package_id = entry["id"]
            target = package_version(package_id, repository)
            row = {**entry, "targetVersion": target, "currentVersion": None, "targetExists": None, "blockers": []}
            try:
                versions = published_versions(fetch_json(f"{FEED}/{package_id.lower()}/index.json"), package_id)
                row["currentVersion"] = max(versions, key=published_key, default=None)
                row["targetExists"] = target in versions
            except (OSError, ValueError) as error:
                row["blockers"].append(f"Could not verify NuGet versions: {error}")
            row["selected"] = package_id in selected_ids if selected_ids is not None else row["targetExists"] is not True
            if row["selected"]:
                row["blockers"] = package_blockers(row)
            rows.append(row)

        shared = next(row for row in rows if row["id"] == SHARED_ID)
        if shared["targetExists"] is not True:
            for row in rows:
                if row["selected"] and row.get("requiresShared") and row["targetExists"] is not True:
                    if not shared["selected"]:
                        row["blockers"].append(f"Package requires {SHARED_ID} {shared['targetVersion']}; select it in the same batch")
                    elif shared["blockers"]:
                        row["blockers"].append(f"Required package {SHARED_ID} {shared['targetVersion']} is blocked")

        selected = [row for row in rows if row["selected"]]
        blockers = [f"{row['id']}: {reason}" for row in selected for reason in row["blockers"]]
        if blockers:
            return {**repository, "status": "blocked", "reason": "\n".join(blockers), "packages": rows, "publishPackages": []}
        ordered = sorted((row["id"] for row in selected), key=lambda name: name != SHARED_ID)
        return {**repository, "status": "release-required" if ordered else "aligned",
                "packages": rows, "publishPackages": ordered}
    except (OSError, ValueError, TypeError, KeyError, ET.ParseError) as error:
        return {"status": "blocked", "reason": str(error), "publishPackages": []}


def check_repository_version(result):
    """The repository must still declare the version the plan was resolved from."""
    if result["status"] == "blocked":
        raise ValueError(result["reason"])
    repository = read_repository_version()
    if any(result.get(key) != value for key, value in repository.items()):
        raise ValueError("build/Version.props changed while the release was being resolved")


def write_summary(path, result):
    lines = [f"### Release plan · {result['status']}", ""]
    rows = [row for row in result.get("packages", []) if row["selected"]]
    for row in rows:
        current = row["currentVersion"] or ("unknown" if row["targetExists"] is None else "first release")
        state = "Blocked" if row["blockers"] else "Eligible"
        lines.append(f"- **{row['id']} {row['targetVersion']}** · NuGet {current} · {state}")
        lines.extend(f"  - {' '.join(reason.splitlines())}" for reason in row["blockers"])
    if not rows:
        lines.append(result.get("reason", "All target package versions are already on NuGet."))
    with path.open("a", encoding="utf-8") as summary:
        summary.write("\n".join(lines) + "\n\n")


def shared_archive_available(version):
    package_id = SHARED_ID.lower()
    index = fetch_json(f"{FEED}/{package_id}/index.json")
    if version not in published_versions(index, SHARED_ID):
        return False
    url = f"{FEED}/{package_id}/{version}/{package_id}.{version}.nupkg"
    try:
        with urllib.request.urlopen(urllib.request.Request(url, method="HEAD"), timeout=15):
            return True
    except urllib.error.HTTPError as error:
        if error.code == 404:
            return False
        raise


def wait_for_shared(version, timeout):
    deadline = time.monotonic() + timeout
    while True:
        pending = f"{SHARED_ID} {version} is not yet available on the public feed"
        try:
            if shared_archive_available(version):
                return
        except urllib.error.HTTPError as error:
            if error.code not in {408, 429} and not 500 <= error.code < 600:
                raise
            pending = f"The public feed returned HTTP {error.code} while checking {SHARED_ID} {version}"
        except (urllib.error.URLError, TimeoutError) as error:
            pending = f"Could not reach the public feed while checking {SHARED_ID} {version}: {error}"
        remaining = deadline - time.monotonic()
        if remaining <= 0:
            raise TimeoutError(f"Timed out waiting for {SHARED_ID} {version} to become restorable. {pending}.")
        print(pending, flush=True)
        time.sleep(min(15, remaining))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--packages", help="Comma-separated font package IDs; omitted selects only packages missing the repository version")
    parser.add_argument("--check-repository", action="store_true")
    parser.add_argument("--output", type=Path)
    parser.add_argument("--summary", type=Path, help="Append a per-package Markdown summary")
    shared = parser.add_mutually_exclusive_group()
    shared.add_argument("--require-shared", action="store_true", help="Check the public Shared dependency once")
    shared.add_argument("--wait-for-shared", type=int, metavar="SECONDS", help="Wait for the public Shared dependency")
    args = parser.parse_args()
    if args.wait_for_shared is not None and args.wait_for_shared <= 0:
        parser.error("--wait-for-shared must be a positive number of seconds")
    if args.require_shared or args.wait_for_shared is not None:
        try:
            version = read_repository_version()["sharedVersion"]
            if args.wait_for_shared is not None:
                wait_for_shared(version, args.wait_for_shared)
            elif not shared_archive_available(version):
                raise ValueError(f"{SHARED_ID} {version} is not yet available on the public feed")
            print(f"Available on the public feed: {SHARED_ID} {version}")
            return 0
        except (OSError, ValueError, ET.ParseError) as error:
            print(str(error), file=sys.stderr)
            return 2
    selected = [value.strip() for value in args.packages.split(",")] if args.packages else None
    result = resolve_release(selected_ids=selected)
    if args.check_repository and result["status"] != "blocked":
        try:
            check_repository_version(result)
        except ValueError as error:
            result = {"status": "blocked", "reason": str(error), "publishPackages": []}
    serialized = json.dumps(result, ensure_ascii=False, indent=2) + "\n"
    if args.output:
        args.output.write_text(serialized, encoding="utf-8")
    if args.summary:
        write_summary(args.summary, result)
    print(serialized, end="")
    return 2 if result["status"] == "blocked" else 0


if __name__ == "__main__":
    sys.exit(main())
