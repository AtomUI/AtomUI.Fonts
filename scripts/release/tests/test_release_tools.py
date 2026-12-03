import importlib.util
import io
import json
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch
import urllib.error

TOOLS = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(TOOLS))

SANS, SANS_INDEX = "AtomUI.Fonts.AlibabaSans", "atomui.fonts.alibabasans"
PUHUITI, PUHUITI_INDEX = "AtomUI.Fonts.AlibabaPuHuiTi", "atomui.fonts.alibabapuhuiti"
SHARED, SHARED_INDEX = "AtomUI.Fonts.Shared", "atomui.fonts.shared"
INTER, INTER_INDEX = "AtomUI.Fonts.Inter", "atomui.fonts.inter"
MONO, MONO_INDEX = "AtomUI.Fonts.JetBrainsMono", "atomui.fonts.jetbrainsmono"
REPOSITORY = {"targetVersion": "7.0.0", "sharedVersion": "1.0.0", "avaloniaVersion": "12.2.0"}


def load_resolver():
    spec = importlib.util.spec_from_file_location("resolve_release_version", TOOLS / "resolve_release_version.py")
    if not spec or not spec.loader:
        return None
    module = importlib.util.module_from_spec(spec)
    sys.modules[spec.name] = module
    spec.loader.exec_module(module)
    return module


class ReleaseResolutionTests(unittest.TestCase):
    """The default fixture has unshipped Alibaba updates and all other targets published."""

    def resolve(self, published=None, selected=None, repository=REPOSITORY):
        resolver = load_resolver()
        self.assertIsNotNone(resolver, "The release resolver must exist")
        indexes = {SANS_INDEX: ["6.3.1"], PUHUITI_INDEX: ["6.3.1"], SHARED_INDEX: ["1.0.0"],
                   INTER_INDEX: ["7.0.0"], MONO_INDEX: ["7.0.0"]}
        indexes.update(published or {})

        def fetch(url):
            values = indexes[url.split("/")[-2]]
            if isinstance(values, Exception):
                raise values
            return None if values is None else {"versions": values}

        return resolver.resolve_release(fetch_json=fetch, repository_version=repository, selected_ids=selected)

    def test_the_repository_version_drives_the_plan(self):
        result = self.resolve(selected=[PUHUITI])
        self.assertEqual("release-required", result["status"])
        self.assertEqual("7.0.0", result["targetVersion"])
        self.assertEqual("12.2.0", result["avaloniaVersion"])
        self.assertEqual([PUHUITI], result["publishPackages"])
        self.assertEqual(["1.0.0", "6.3.1", "6.3.1", "7.0.0", "7.0.0"],
                         [row["currentVersion"] for row in result["packages"]])

    def test_all_family_packages_share_one_version_and_shared_keeps_its_own(self):
        repository = {**REPOSITORY, "targetVersion": "7.1.0"}
        result = self.resolve(selected=[PUHUITI, INTER, MONO], repository=repository)
        self.assertEqual("release-required", result["status"])
        self.assertEqual([PUHUITI, INTER, MONO], result["publishPackages"])
        versions = {row["id"]: row["targetVersion"] for row in result["packages"]}
        self.assertEqual({SHARED: "1.0.0", SANS: "7.1.0", PUHUITI: "7.1.0", INTER: "7.1.0", MONO: "7.1.0"}, versions)

    def test_only_packages_missing_the_repository_version_are_selected(self):
        result = self.resolve({SANS_INDEX: ["7.0.0"]})
        self.assertEqual("release-required", result["status"])
        self.assertEqual([PUHUITI], result["publishPackages"])

    def test_everything_published_is_a_noop(self):
        result = self.resolve({SANS_INDEX: ["7.0.0"], PUHUITI_INDEX: ["7.0.0"]})
        self.assertEqual("aligned", result["status"])
        self.assertEqual([], result["publishPackages"])

    def test_a_published_version_above_the_repository_version_blocks(self):
        result = self.resolve({PUHUITI_INDEX: ["7.0.1"]}, selected=[PUHUITI])
        self.assertEqual("blocked", result["status"])
        self.assertIn("above", result["reason"])

    def test_a_prerelease_of_the_repository_version_does_not_block(self):
        result = self.resolve({PUHUITI_INDEX: ["7.0.0-rc.1"]}, selected=[PUHUITI])
        self.assertEqual("release-required", result["status"])
        self.assertEqual([PUHUITI], result["publishPackages"])

    def test_a_never_published_package_is_a_first_publication(self):
        result = self.resolve({PUHUITI_INDEX: None}, selected=[PUHUITI])
        self.assertEqual("release-required", result["status"])
        self.assertIsNone(next(row for row in result["packages"] if row["id"] == PUHUITI)["currentVersion"])

    def test_shared_is_selected_before_a_dependent_even_when_input_order_is_reversed(self):
        result = self.resolve({SHARED_INDEX: None}, selected=[PUHUITI, SHARED])
        self.assertEqual("release-required", result["status"])
        self.assertEqual([SHARED, PUHUITI], result["publishPackages"])
        self.assertEqual("1.0.0", next(row for row in result["packages"] if row["id"] == SHARED)["targetVersion"])

    def test_dependent_selection_requires_shared_or_a_published_shared_lower_bound(self):
        result = self.resolve({SHARED_INDEX: ["1.1.0"]}, selected=[PUHUITI])
        self.assertEqual("blocked", result["status"])
        self.assertIn(f"requires {SHARED} 1.0.0", result["reason"])
        result = self.resolve({SHARED_INDEX: ["1.0.0", "1.1.0"]}, selected=[PUHUITI])
        self.assertEqual([PUHUITI], result["publishPackages"])

    def test_shared_can_be_released_independently_of_family_versions(self):
        result = self.resolve({SHARED_INDEX: None, SANS_INDEX: ["9.0.0"]}, selected=[SHARED])
        self.assertEqual([SHARED], result["publishPackages"])

    def test_dependent_upload_checks_that_the_shared_archive_is_available(self):
        resolver = load_resolver()
        with patch.object(sys, "argv", ["resolve_release_version.py", "--require-shared"]), \
                patch.object(resolver, "read_repository_version", return_value=REPOSITORY), \
                patch.object(resolver, "fetch_json", return_value={"versions": ["1.0.0"]}), \
                patch("urllib.request.urlopen", return_value=io.BytesIO()) as download, \
                patch("sys.stdout", new_callable=io.StringIO), patch("sys.stderr", new_callable=io.StringIO):
            self.assertEqual(0, resolver.main())
            request = download.call_args.args[0]
            self.assertEqual("HEAD", request.get_method())
            self.assertTrue(request.full_url.endswith(f"/{SHARED_INDEX}/1.0.0/{SHARED_INDEX}.1.0.0.nupkg"))
            download.side_effect = urllib.error.HTTPError(request.full_url, 404, "missing", None, None)
            self.assertEqual(2, resolver.main())

    def test_waits_through_shared_indexing_and_transient_feed_errors(self):
        resolver = load_resolver()
        slow_down = urllib.error.HTTPError(resolver.FEED, 429, "rate limited", None, None)
        now = 0

        def advance(seconds):
            nonlocal now
            now += seconds

        with patch.object(resolver, "shared_archive_available",
                          side_effect=[False] * 107 + [slow_down, True]) as probe, \
                patch.object(resolver.time, "monotonic", side_effect=lambda: now), \
                patch.object(resolver.time, "sleep", side_effect=advance), patch("sys.stdout", new_callable=io.StringIO):
            resolver.wait_for_shared("1.0.0", 3600)
            self.assertEqual(109, probe.call_count)
            self.assertEqual(27 * 60, now)

    def test_shared_wait_stops_at_the_deadline(self):
        resolver = load_resolver()
        with patch.object(resolver, "shared_archive_available", return_value=False), \
                patch.object(resolver.time, "monotonic", side_effect=[0, 0, 10]), \
                patch.object(resolver.time, "sleep") as sleep, patch("sys.stdout", new_callable=io.StringIO):
            with self.assertRaisesRegex(TimeoutError, "Shared 1.0.0 to become restorable"):
                resolver.wait_for_shared("1.0.0", 10)
            sleep.assert_called_once_with(10)

    def test_shared_wait_fails_immediately_on_a_permanent_http_error(self):
        resolver = load_resolver()
        forbidden = urllib.error.HTTPError(resolver.FEED, 403, "forbidden", None, None)
        with patch.object(resolver, "shared_archive_available", side_effect=forbidden), \
                patch.object(resolver.time, "sleep") as sleep:
            with self.assertRaises(urllib.error.HTTPError):
                resolver.wait_for_shared("1.0.0", 1200)
            sleep.assert_not_called()

    def test_selecting_an_already_published_version_is_rejected(self):
        result = self.resolve({SANS_INDEX: ["7.0.0"]}, selected=[SANS])
        self.assertEqual("blocked", result["status"])
        self.assertIn("already published", result["reason"])

    def test_a_repository_version_tied_to_another_version_is_rejected(self):
        for repository in [{**REPOSITORY, "targetVersion": "$(AtomUIVersion)"},
                           {**REPOSITORY, "targetVersion": "7.0.0-preview.1"},
                           {**REPOSITORY, "sharedVersion": "1.0.0-preview.1"},
                           {**REPOSITORY, "avaloniaVersion": "12.2"}]:
            with self.subTest(repository=repository):
                self.assertEqual("blocked", self.resolve(repository=repository)["status"])

    def test_network_failure_does_not_look_like_an_empty_package_index(self):
        published = {PUHUITI_INDEX: OSError("offline")}
        result = self.resolve(published, selected=[PUHUITI])
        self.assertEqual("blocked", result["status"])
        row = next(row for row in result["packages"] if row["id"] == PUHUITI)
        self.assertIsNone(row["targetExists"])
        self.assertIn("offline", row["blockers"][0])
        self.assertEqual([SANS], self.resolve(published, selected=[SANS])["publishPackages"])

    def test_publication_eligibility_is_independent_of_font_license_status(self):
        result = self.resolve()
        self.assertEqual("release-required", result["status"])
        self.assertEqual([SANS, PUHUITI], result["publishPackages"])

    def test_approved_alibaba_632_release_requires_both_target_versions_to_be_unpublished(self):
        repository = {**REPOSITORY, "targetVersion": "6.3.2"}
        result = self.resolve(selected=[SANS, PUHUITI], repository=repository)
        self.assertEqual("release-required", result["status"])
        self.assertEqual([SANS, PUHUITI], result["publishPackages"])
        result = self.resolve({SANS_INDEX: ["6.3.2"]}, selected=[SANS, PUHUITI], repository=repository)
        self.assertEqual("blocked", result["status"])
        self.assertEqual([], result["publishPackages"])
        self.assertIn(f"{SANS}: Target 6.3.2 is already published", result["reason"])

    def test_both_alibaba_packages_report_their_minimum_version_in_one_plan(self):
        repository = {**REPOSITORY, "targetVersion": "6.4.0"}
        result = self.resolve(selected=[SANS, PUHUITI], repository=repository)
        self.assertEqual("blocked", result["status"])
        self.assertEqual([], result["publishPackages"])
        selected = {row["id"]: row for row in result["packages"] if row["selected"]}
        self.assertEqual({SANS, PUHUITI}, set(selected))
        for row in selected.values():
            self.assertEqual("6.3.1", row["currentVersion"])
            self.assertIn("require at least 7.0.0", row["blockers"][0])

    def test_a_blocked_selection_does_not_authorize_an_eligible_package_in_the_batch(self):
        published = {PUHUITI_INDEX: ["7.0.0"]}
        result = self.resolve(published, selected=[SANS, PUHUITI])
        self.assertEqual("blocked", result["status"])
        self.assertEqual([], result["publishPackages"])
        self.assertEqual([], next(row for row in result["packages"] if row["id"] == SANS)["blockers"])
        self.assertEqual([SANS], self.resolve(published, selected=[SANS])["publishPackages"])

    def test_blocked_preflight_writes_both_the_json_report_and_github_summary(self):
        resolver = load_resolver()
        result = self.resolve(selected=[SANS, PUHUITI], repository={**REPOSITORY, "targetVersion": "6.4.0"})
        with TemporaryDirectory() as directory:
            output = Path(directory) / "release-plan.json"
            summary = Path(directory) / "summary.md"
            arguments = ["resolve_release_version.py", "--check-repository", "--output", str(output), "--summary", str(summary)]
            with patch.object(sys, "argv", arguments), patch.object(resolver, "resolve_release", return_value=result), \
                    patch("sys.stdout", new_callable=io.StringIO):
                self.assertEqual(2, resolver.main())
            self.assertEqual(result, json.loads(output.read_text(encoding="utf-8")))
            markdown = summary.read_text(encoding="utf-8")
            for package in (SANS, PUHUITI):
                self.assertIn(f"**{package} 6.4.0** · NuGet 6.3.1 · Blocked", markdown)
            self.assertEqual(2, markdown.count("require at least 7.0.0"))

    def test_malformed_prerelease_string_is_not_an_empty_font_index(self):
        self.assertEqual("blocked", self.resolve({PUHUITI_INDEX: ["not-a-version"]}, selected=[PUHUITI])["status"])

    def test_unknown_selection_is_rejected(self):
        self.assertEqual("blocked", self.resolve(selected=["Other.Package"])["status"])

    def test_successful_http_json_null_is_not_a_missing_package(self):
        resolver = load_resolver()
        self.assertIsNotNone(resolver)
        with patch("urllib.request.urlopen", return_value=io.BytesIO(b"null")):
            with self.assertRaises(ValueError):
                resolver.fetch_json("https://example.invalid/font/index.json")
        with patch("urllib.request.urlopen", side_effect=urllib.error.HTTPError("https://example.invalid/font/index.json", 404, "missing", None, None)):
            self.assertIsNone(resolver.fetch_json("https://example.invalid/font/index.json"))

    def test_the_repository_declares_an_independent_stable_version(self):
        repository = load_resolver().read_repository_version()
        stable = r"^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)$"
        self.assertRegex(repository["targetVersion"], stable)
        self.assertRegex(repository["sharedVersion"], stable)
        self.assertRegex(repository["avaloniaVersion"], stable)

    def test_repository_check_rejects_a_version_changed_after_resolving(self):
        resolver = load_resolver()
        result = {**resolver.read_repository_version(), "status": "release-required", "publishPackages": []}
        resolver.check_repository_version(result)
        with patch.object(resolver, "read_repository_version", return_value={"targetVersion": "0.0.1", "avaloniaVersion": "0.0.1"}):
            with self.assertRaises(ValueError):
                resolver.check_repository_version(result)
        with self.assertRaises(ValueError):
            resolver.check_repository_version({"status": "blocked", "reason": "offline", "publishPackages": []})


if __name__ == "__main__":
    unittest.main()
