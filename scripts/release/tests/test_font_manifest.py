import importlib
from pathlib import Path
import struct
import sys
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
        metadata = self.tool().read_font_metadata(sfnt({b"OS/2": b"\0\0\0\0\x01\x90\0\0", b"name": b"\0" * 6}))
        self.assertEqual(400, metadata["weight"])

    def test_rejects_variable_and_collection_fonts(self):
        tool = self.tool()
        with self.assertRaisesRegex(ValueError, "Variable fonts"):
            tool.read_font_metadata(sfnt({b"OS/2": b"\0" * 8, b"name": b"\0" * 6, b"fvar": b"\0" * 16}))
        with self.assertRaisesRegex(ValueError, "static font"):
            tool.read_font_metadata(b"ttcf" + b"\0" * 32)

    def test_the_repository_fonts_pass_the_source_checks(self):
        tool = self.tool()
        for package_id in ["AtomUI.Fonts.AlibabaSans", "AtomUI.Fonts.AlibabaPuHuiTi"]:
            with self.subTest(package_id=package_id):
                manifest, payloads = tool.validate_source_manifest(TOOLS.parents[1] / "src" / package_id / "font-manifest.json")
                self.assertEqual(package_id, manifest["packageId"])
                self.assertEqual(len(manifest["faces"]), len(payloads))


if __name__ == "__main__":
    unittest.main()
