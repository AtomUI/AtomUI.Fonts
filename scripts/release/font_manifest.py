"""Read and verify original font metadata using the standard library."""
from __future__ import annotations

import hashlib
import json
from pathlib import Path, PurePosixPath
import struct


def read_font_metadata(data):
    if data[:4] not in (b"OTTO", b"\0\1\0\0", b"true"):
        raise ValueError("Unsupported or invalid static font")
    count = struct.unpack_from(">H", data, 4)[0]
    tables = {}
    for index in range(count):
        tag, _, offset, length = struct.unpack_from(">4sIII", data, 12 + index * 16)
        if offset + length > len(data):
            raise ValueError("Font table exceeds file bounds")
        tables[tag] = (offset, length)
    if b"fvar" in tables:
        raise ValueError("Variable fonts are not supported")
    weight = struct.unpack_from(">H", data, tables[b"OS/2"][0] + 4)[0]
    offset, _ = tables[b"name"]
    _, count, storage = struct.unpack_from(">HHH", data, offset)
    names = {}
    for index in range(count):
        platform, _, _, name_id, size, begin = struct.unpack_from(">HHHHHH", data, offset + 6 + index * 12)
        if platform not in (0, 3):
            continue
        raw = data[offset + storage + begin:offset + storage + begin + size]
        names.setdefault(name_id, set()).add(raw.decode("utf-16-be"))
    return {"weight": weight, "familyNames": names.get(16, set()) | names.get(1, set()),
            "versions": names.get(5, set())}


def validate_source_manifest(path):
    path = Path(path)
    manifest = json.loads(path.read_text())
    root = path.parent.resolve()
    faces = manifest["faces"]
    if not faces or len({face["file"] for face in faces}) != len(faces):
        raise ValueError("Font manifest must contain distinct original files")
    declared = set()
    payloads = []
    for face in faces:
        relative = PurePosixPath(face["file"])
        if relative.is_absolute() or ".." in relative.parts or relative.parts[0] != "Assets":
            raise ValueError("Font paths must remain under Assets")
        asset = root.joinpath(*relative.parts)
        if not asset.resolve().is_relative_to(root):
            raise ValueError("Font source escapes its project")
        data = asset.read_bytes()
        if hashlib.sha256(data).hexdigest() != face["sha256"]:
            raise ValueError(f"Font hash mismatch: {asset.name}")
        metadata = read_font_metadata(data)
        if metadata["weight"] != face["weight"] or face["style"] != "Normal":
            raise ValueError(f"Original font variant mismatch: {asset.name}")
        if manifest["familyName"] not in metadata["familyNames"] or manifest["sourceVersion"] not in metadata["versions"]:
            raise ValueError(f"Original font family/version mismatch: {asset.name}")
        declared.add(asset.resolve())
        payloads.append(data)
    actual = {p.resolve() for p in (root / "Assets").rglob("*") if p.suffix.lower() in (".ttf", ".otf")}
    if actual != declared:
        raise ValueError("Assets and manifest must list exactly the same font files")
    for name in [manifest["license"], "PACKAGE-LICENSE.txt", "README.nuget.md"]:
        if not (root / name).is_file() or (root / name).stat().st_size < 80:
            raise ValueError(f"Missing package documentation: {name}")
    if not manifest["familyUri"].startswith("fonts:") or manifest["familyUri"].split("#")[-1] != manifest["familyName"]:
        raise ValueError("Family URI must use the internal font family name")
    return manifest, payloads
