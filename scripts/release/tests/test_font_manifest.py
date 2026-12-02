import importlib
import json
from pathlib import Path
from shutil import copytree
import struct
import sys
from tempfile import TemporaryDirectory
import unittest

TOOLS = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(TOOLS))


def sfnt(tables):
    """Assemble a minimal SFNT file from raw table payloads."""
    tags = sorted(tables)
    header = b"OTTO" + struct.pack(">HHHH", len(tags), 0, 0, 0)
    offset = 12 + 16 * len(tags)
    records, body = b"", b""
    for tag in tags:
        data = tables[tag]
        records += struct.pack(">4sIII", tag, 0, offset, len(data))
        body += data
        offset += len(data)
    return header + records + body


class FontManifestTests(unittest.TestCase):
    def tool(self):
        return importlib.import_module("font_manifest")

    def test_reads_weight_from_the_os2_table(self):
        table = bytearray(64)
        struct.pack_into(">H", table, 4, 400)
        metadata = self.tool().read_font_metadata(sfnt({b"OS/2": table, b"name": b"\0" * 6}))
        self.assertEqual(400, metadata["weight"])
        self.assertEqual("Normal", metadata["style"])

    def test_rejects_variable_and_collection_fonts(self):
        tool = self.tool()
        with self.assertRaisesRegex(ValueError, "Variable fonts"):
            tool.read_font_metadata(sfnt({b"OS/2": b"\0" * 8, b"name": b"\0" * 6, b"fvar": b"\0" * 16}))
        with self.assertRaisesRegex(ValueError, "static font"):
            tool.read_font_metadata(b"ttcf" + b"\0" * 32)

    def test_the_repository_fonts_pass_the_source_checks(self):
        tool = self.tool()
        for entry in importlib.import_module("resolve_release_version").read_packages():
            if "manifest" not in entry:
                continue
            package_id = entry["id"]
            with self.subTest(package_id=package_id):
                manifest, payloads = tool.validate_source_manifest(TOOLS.parents[1] / entry["manifest"])
                self.assertEqual(package_id, manifest["packageId"])
                self.assertEqual(len(manifest["faces"]), len(payloads))

    def test_rejects_oblique_font_metadata(self):
        table = bytearray(64)
        struct.pack_into(">H", table, 62, 1 << 9)
        with self.assertRaisesRegex(ValueError, "Oblique fonts"):
            self.tool().read_font_metadata(sfnt({b"OS/2": table, b"name": b"\0" * 6}))

    def test_italic_metadata_cannot_be_mislabeled_or_duplicated(self):
        source = TOOLS.parents[1] / "src/AtomUI.Fonts.JetBrainsMono"
        with TemporaryDirectory() as directory:
            project = Path(directory) / "font"
            copytree(source, project)
            path = project / "font-manifest.json"
            manifest = json.loads(path.read_text())
            italic = next(face for face in manifest["faces"] if face["style"] == "Italic")
            italic["style"] = "Normal"
            path.write_text(json.dumps(manifest))
            with self.assertRaisesRegex(ValueError, "Original font variant mismatch"):
                self.tool().validate_source_manifest(path)

            italic["style"] = "Italic"
            duplicate = {**italic, "file": "Assets/duplicate.ttf"}
            (project / duplicate["file"]).write_bytes((project / italic["file"]).read_bytes())
            manifest["faces"].append(duplicate)
            path.write_text(json.dumps(manifest))
            with self.assertRaisesRegex(ValueError, "Duplicate font weight and style"):
                self.tool().validate_source_manifest(path)


if __name__ == "__main__":
    unittest.main()
