import importlib
import json
from pathlib import Path
import sys
import tempfile
import unittest
import zipfile
from unittest.mock import patch

TOOLS = Path(__file__).resolve().parents[1]
ROOT = TOOLS.parents[1]
sys.path.insert(0, str(TOOLS))

VERSION = "6.3.2"
SHARED = "AtomUI.Fonts.Shared"
SHARED_VERSION = "1.0.0"


class PackageValidationTests(unittest.TestCase):
    def tool(self):
        self.assertTrue((TOOLS / "validate_nupkg.py").exists(), "Package validator must exist")
        return importlib.import_module("validate_nupkg")

    def package(self, folder, *, extra=None, commit="a" * 40, dependency=None, missing=None, with_docs=True,
                package_id="AtomUI.Fonts.AlibabaSans", source_id=None):
        """A synthetic package built from the real sources; `dependency` replaces the nuspec dependency of each group."""
        tool = self.tool()
        avalonia = tool.read_repository_version()["avaloniaVersion"]
        source = ROOT / "src" / (source_id or package_id)
        is_shared = package_id == SHARED
        version = SHARED_VERSION if is_shared else VERSION
        license_file = "LICENSE" if is_shared else "PACKAGE-LICENSE.txt"
        fake_dll = b"MZ"
        files = {"LICENSE": (ROOT / "LICENSE").read_bytes(), "logo.png": (ROOT / "resources/logo.png").read_bytes(),
                 "README.nuget.md": (source / "README.nuget.md").read_bytes(), "_rels/.rels": b"",
                 "[Content_Types].xml": b""}
        if not is_shared:
            manifest = json.loads((source / "font-manifest.json").read_text())
            fake_dll += b"".join((source / face["file"]).read_bytes() for face in manifest["faces"])
            for name in ("font-manifest.json", license_file, manifest["license"]):
                files[name] = (source / name).read_bytes()
        for tfm in ["net8.0", "net10.0", "net11.0"]:
            files[f"lib/{tfm}/{package_id}.dll"] = fake_dll
            if with_docs:
                files[f"lib/{tfm}/{package_id}.xml"] = b"<doc />"
        if dependency is None:
            dependency = f'<dependency id="Avalonia" version="{avalonia}" />'
            if not is_shared:
                dependency += f'<dependency id="{SHARED}" version="{SHARED_VERSION}" />'
        groups = "".join(f'<group targetFramework="{tfm}">{dependency}</group>' for tfm in ["net8.0", "net10.0", "net11.0"])
        files[f"{package_id}.nuspec"] = (
            f'<package><metadata><id>{package_id}</id><version>{version}</version><license type="file">{license_file}</license>'
            '<authors>Author</authors><description>Description</description><tags>Fonts</tags>'
            f'<readme>README.nuget.md</readme><icon>logo.png</icon>'
            f'<repository type="git" url="https://github.com/AtomUI/AtomUI.Fonts" commit="{commit}" />'
            f"<dependencies>{groups}</dependencies></metadata></package>").encode()
        if missing:
            files.pop(missing)
        if extra:
            files.update(extra)
        path = Path(folder) / f"{package_id}.{version}.nupkg"
        with zipfile.ZipFile(path, "w") as archive:
            for name, data in files.items():
                archive.writestr(name, data)
        return path

    def test_validates_each_framework_embedded_font_bytes_and_docs(self):
        tool = self.tool()
        for package_id in ["AtomUI.Fonts.AlibabaSans", "AtomUI.Fonts.AlibabaPuHuiTi"]:
            with self.subTest(package_id=package_id), tempfile.TemporaryDirectory() as folder:
                report = tool.validate_package(self.package(folder, package_id=package_id, source_id=package_id), VERSION, "a" * 40)
                self.assertEqual(package_id, report["packageId"])
                self.assertEqual(tool.read_repository_version()["avaloniaVersion"], report["avaloniaVersion"])
                self.assertEqual(64, len(report["sha256"]))

    def test_rejects_foreign_files_and_traversal(self):
        tool = self.tool()
        for name in ["gallery/FontsGallery.dll", "analyzers/AtomUI.Generator.dll", "buildTransitive/AtomUI.props", "tools/x.dll", "../outside.txt"]:
            with self.subTest(name=name), tempfile.TemporaryDirectory() as folder:
                with self.assertRaises(ValueError):
                    tool.validate_package(self.package(folder, extra={name: b"unexpected"}), VERSION, "a" * 40)

    def test_rejects_a_wrong_source_commit(self):
        tool = self.tool()
        with tempfile.TemporaryDirectory() as folder:
            with self.assertRaises(ValueError):
                tool.validate_package(self.package(folder, commit="b" * 40), VERSION, "a" * 40)

    def test_family_requires_avalonia_and_shared_lower_bounds(self):
        tool = self.tool()
        avalonia = tool.read_repository_version()["avaloniaVersion"]
        shared = f'<dependency id="{SHARED}" version="{SHARED_VERSION}" />'
        direct_avalonia = f'<dependency id="Avalonia" version="{avalonia}" />'
        for dependency in [f'<dependency id="Avalonia" version="[{avalonia}]" />' + shared,
                           '<dependency id="Avalonia" version="0.0.1" />' + shared,
                           '<dependency id="Avalonia" version="12.*" />' + shared,
                           direct_avalonia, shared,
                           direct_avalonia + shared + '<dependency id="AtomUI.Core" version="6.3.1" />']:
            with self.subTest(dependency=dependency), tempfile.TemporaryDirectory() as folder:
                with self.assertRaises(ValueError):
                    tool.validate_package(self.package(folder, dependency=dependency), VERSION, "a" * 40)

    def test_shared_contains_code_and_avalonia_dependency_only(self):
        tool = self.tool()
        with tempfile.TemporaryDirectory() as folder:
            shared = self.package(folder, package_id=SHARED)
            family = self.package(folder)
            reports = tool.validate_directory(Path(folder), [SHARED, "AtomUI.Fonts.AlibabaSans"], VERSION)
            shared_report = next(report for report in reports if report["packageId"] == SHARED)
            self.assertEqual({"Avalonia": tool.read_repository_version()["avaloniaVersion"]}, shared_report["dependencies"])
            self.assertEqual(0, shared_report["fontFiles"])
            self.assertEqual({shared.name, family.name}, {report["file"] for report in reports})

    def test_shared_rejects_font_metadata_or_a_family_dependency(self):
        tool = self.tool()
        avalonia = tool.read_repository_version()["avaloniaVersion"]
        dependency = f'<dependency id="Avalonia" version="{avalonia}" /><dependency id="AtomUI.Fonts.AlibabaSans" version="{VERSION}" />'
        for kwargs in [{"extra": {"font-manifest.json": b"{}"}}, {"dependency": dependency}]:
            with self.subTest(kwargs=kwargs), tempfile.TemporaryDirectory() as folder:
                with self.assertRaises(ValueError):
                    tool.validate_package(self.package(folder, package_id=SHARED, **kwargs), SHARED_VERSION)

    def test_consumer_proof_must_match_each_candidate_in_both_modes(self):
        tool = self.tool()
        probe = importlib.import_module("verify_candidate_consumption")
        with tempfile.TemporaryDirectory() as folder:
            self.package(folder, package_id=SHARED)
            candidates = tool.validate_directory(Path(folder), [SHARED], VERSION)
            restored = {key: candidates[0][key] for key in ("packageId", "version", "sha256")}
            report = {"rid": "osx-arm64",
                      "runs": {mode: list(tool.FRAMEWORKS) for mode in ("framework-dependent", "native-aot")},
                      "restored": {"framework-dependent": [restored], "native-aot": [restored.copy()]}}
            report_file = Path(folder) / probe.REPORT
            report_file.write_text(json.dumps(report))
            with patch("sys.stdout"):
                probe.verify_report(Path(folder), candidates)
            report["restored"]["native-aot"][0]["sha256"] = "0" * 64
            report_file.write_text(json.dumps(report))
            with self.assertRaisesRegex(ValueError, "does not match"):
                probe.verify_report(Path(folder), candidates)

    def test_family_rejects_a_manifest_with_only_a_whitespace_change(self):
        tool = self.tool()
        source = ROOT / "src/AtomUI.Fonts.AlibabaSans/font-manifest.json"
        with tempfile.TemporaryDirectory() as folder, self.assertRaises(ValueError):
            tool.validate_package(self.package(folder, extra={"font-manifest.json": source.read_bytes() + b"\n"}), VERSION)

    def test_rejects_missing_font_payload_framework_or_docs(self):
        tool = self.tool()
        package_id = "AtomUI.Fonts.AlibabaSans"
        for kwargs in [{"extra": {f"lib/net8.0/{package_id}.dll": b"MZ-without-fonts"}},
                       {"missing": f"lib/net10.0/{package_id}.dll"},
                       {"missing": f"lib/net11.0/{package_id}.dll"},
                       {"with_docs": False}]:
            with self.subTest(kwargs=kwargs), tempfile.TemporaryDirectory() as folder:
                with self.assertRaises(ValueError):
                    tool.validate_package(self.package(folder, **kwargs), VERSION, "a" * 40)

    def test_rejects_a_package_id_outside_the_naming_rule(self):
        tool = self.tool()
        with tempfile.TemporaryDirectory() as folder, patch.object(
                tool, "read_packages", return_value=[{"id": "AtomUI.Fonts.alibabasans", "project": "", "manifest": "src/AtomUI.Fonts.AlibabaSans/font-manifest.json"}]):
            with self.assertRaises(ValueError):
                tool.validate_package(self.package(folder, package_id="AtomUI.Fonts.alibabasans",
                                                   source_id="AtomUI.Fonts.AlibabaSans"), VERSION, "a" * 40)

    def test_rejects_extra_or_missing_archive_packages(self):
        tool = self.tool()
        with tempfile.TemporaryDirectory() as folder:
            self.package(folder)
            (Path(folder) / f"Other.{VERSION}.nupkg").write_bytes(b"other")
            with self.assertRaises(ValueError):
                tool.validate_directory(Path(folder), ["AtomUI.Fonts.AlibabaSans"], VERSION, None)


if __name__ == "__main__":
    unittest.main()
