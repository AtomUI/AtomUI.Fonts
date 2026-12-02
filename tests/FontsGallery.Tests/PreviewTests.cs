using System.Text.Json;
using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Platform;
using AtomUI.Toolkits.GalleryBase.Configuration;
using ReactiveUI;
using FontsGallery.Models;
using FontsGallery.ViewModels;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
namespace FontsGallery.Tests;

public class PreviewTests
{
    static PreviewTests() => AppBuilder.Configure<Application>().UseSkia()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();

    [Fact]
    public void Selection_round_trip_updates_family_on_the_same_model()
    {
        using var model = new FontPreviewViewModel();
        var original = model.SelectedFont;
        model.SelectedFont = FontCatalog.All[1];
        Assert.Equal(FontCatalog.All[1].FamilyUri, model.PreviewFontFamily.ToString());
        model.SelectedFont = original;
        Assert.Equal(original.FamilyUri, model.PreviewFontFamily.ToString());
    }

    [Fact]
    public void Unsupported_weight_resets_to_original_regular_variant()
    {
        using var model = new FontPreviewViewModel();
        model.SelectedFace = model.SelectedFont.Faces.Single(face => face.Weight == 900);
        Assert.Equal(FontWeight.Black, model.PreviewWeight);
        model.SelectedFont = FontCatalog.All[1];
        Assert.Equal(400, model.SelectedFace.Weight);
        Assert.Equal(FontWeight.Normal, model.PreviewWeight);
        Assert.Single(model.AvailableFaces);
        model.SelectedFont = FontCatalog.All[0];
        Assert.Equal(400, model.SelectedFace.Weight);
    }

    [Fact]
    public void Custom_input_and_typography_survive_selection_round_trip()
    {
        using var model = new FontPreviewViewModel();
        model.PreviewText = "Custom · 自定义 🦄";
        model.PreviewFontSize = 62;
        model.PreviewLineHeight = 88;
        model.SelectedFont = FontCatalog.All[1];
        model.SelectedFont = FontCatalog.All[0];
        Assert.Equal("Custom · 自定义 🦄", model.PreviewText);
        Assert.Equal(62, model.PreviewFontSize);
        Assert.Equal(88, model.PreviewLineHeight);
    }

    [Fact]
    public void Coverage_reports_original_missing_scalars_even_when_fallback_can_render_them()
    {
        using var model = new FontPreviewViewModel();
        model.PreviewText = "AA中中\n\U0010FFFF";
        Assert.Equal(2, model.MissingGlyphCount);
        Assert.Contains("U+4E2D", model.MissingGlyphReport);
        Assert.Contains("U+10FFFF", model.MissingGlyphReport);
        model.SelectedFont = FontCatalog.All[1];
        Assert.Equal(1, model.MissingGlyphCount);
        Assert.DoesNotContain("U+4E2D", model.MissingGlyphReport);
        model.PreviewText = "Hello 世界";
        Assert.Equal(0, model.MissingGlyphCount);
    }

    [Fact]
    public void Preview_route_retains_each_workspaces_own_state()
    {
        var options = new GalleryBaseOptions();
        FontsGalleryModule.Configure(options);
        var configuration = options.BuildConfiguration();
        var first = new Screen();
        var second = new Screen();
        using var firstPage = (PreviewPageViewModel)configuration.Routes.CreateViewModel("preview", first);
        using var secondPage = (PreviewPageViewModel)configuration.Routes.CreateViewModel("preview", second);
        Assert.NotSame(firstPage, secondPage);
        Assert.Same(firstPage, configuration.Routes.CreateViewModel("preview", first));
    }

    [Fact]
    public void Gallery_navigation_uses_the_brand_logo_and_keeps_community_second()
    {
        var options = new GalleryBaseOptions();
        FontsGalleryModule.Configure(options);
        var configuration = options.BuildConfiguration();
        Assert.Equal("avares://FontsGallery/Assets/atomui-fonts.svg", configuration.Branding.Logo);
        Assert.Equal(new[] { "overview", "community", "catalog", "preview", "information" },
            configuration.NavigationNodes.Select(node => node.Key.ToString()));
    }

    [Fact]
    public void Catalog_pages_filters_and_finds_fonts_with_a_large_inventory()
    {
        var fonts = Enumerable.Range(1, 72).Select(index =>
        {
            var original = FontCatalog.All[index % 2];
            return original with
            {
                FamilyName = $"Specimen Family {index:00}",
                PackageId = $"AtomUI.Fonts.Specimen{index:00}",
                SearchAliases = $"测试字族 {index:00}"
            };
        }).ToArray();
        var model = new FontCatalogViewModel(new Screen(), fonts);

        Assert.Equal(72, model.MatchCount);
        Assert.Equal(6, model.PageCount);
        Assert.Equal(12, model.Page.Count);
        using var navigation = model.NextPage.Execute().Subscribe();
        Assert.Equal(fonts[12], model.Page[0]);

        model.WritingSystem = model.WritingSystems.Single(item => item.Value == FontWritingSystem.Han);
        Assert.Equal(36, model.MatchCount);
        Assert.Equal(3, model.PageCount);
        Assert.False(model.CanGoBack);
        model.Query = "测试字族 71";
        Assert.Equal("AtomUI.Fonts.Specimen71", Assert.Single(model.Page).PackageId);
        model.Query = "AtomUI.Fonts.Specimen01";
        Assert.Equal(fonts[0], Assert.Single(model.Page));
    }

    private sealed class Screen : ReactiveObject, IScreen
    {
        public RoutingState Router { get; } = new();
    }

    [Fact]
    public void Catalog_matches_each_original_font_manifest()
    {
        foreach (var font in FontCatalog.All)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Manifests", font.PackageId, "font-manifest.json");
            using var json = JsonDocument.Parse(File.ReadAllText(path));
            var root = json.RootElement;
            Assert.Equal(root.GetProperty("familyName").GetString(), font.FamilyName);
            Assert.Equal(root.GetProperty("familyUri").GetString(), font.FamilyUri);
            Assert.Equal(root.GetProperty("sourceVersion").GetString(), font.SourceVersion);
            Assert.Equal(root.GetProperty("licenseStatus").GetString(), font.LicenseStatus);
            Assert.Equal(root.GetProperty("source").GetString(), font.SourceUrl);
            var variants = root.GetProperty("faces").EnumerateArray().Select(face => (
                face.GetProperty("weight").GetInt32(), Enum.Parse<FontStyle>(face.GetProperty("style").GetString()!)));
            Assert.Equal(variants, font.Faces.Select(face => (face.Weight, face.Style)));
        }
    }

    [Fact]
    public void Inter_exposes_its_original_faces_and_the_shared_family_install_version()
    {
        var inter = Assert.Single(FontCatalog.All, font => font.PackageId == "AtomUI.Fonts.Inter");
        var overview = new OverviewViewModel(new Screen()) { InstallFont = inter };
        var version = typeof(InterFontConstants).Assembly.GetName().Version!.ToString(3);
        Assert.Equal($"dotnet add package AtomUI.Fonts.Inter --version {version}", overview.CliCommand);
        Assert.Contains(".WithAtomUIInterFont()", overview.RegistrationSnippet);
        Assert.True(AssetLoader.Exists(new Uri("avares://FontsGallery/Assets/Notices/AtomUI.Fonts.Inter.txt")));

        using var preview = new FontPreviewViewModel { SelectedFont = inter };
        preview.SelectedFace = inter.Faces.Single(face => face.Weight == 600);
        preview.PreviewText = "Inter 中";
        Assert.Equal("fonts:AtomUIInter#Inter", preview.PreviewFontFamily.ToString());
        Assert.Equal(FontWeight.SemiBold, preview.PreviewWeight);
        Assert.Equal(1, preview.MissingGlyphCount);
        Assert.Contains("U+4E2D", preview.MissingGlyphReport);
    }

    [Fact]
    public void JetBrains_Mono_previews_original_italic_faces_and_retains_weight_when_switching_families()
    {
        var mono = Assert.Single(FontCatalog.All, font => font.PackageId == "AtomUI.Fonts.JetBrainsMono");
        var inter = Assert.Single(FontCatalog.All, font => font.PackageId == "AtomUI.Fonts.Inter");
        var overview = new OverviewViewModel(new Screen()) { InstallFont = mono };
        var version = typeof(JetBrainsMonoFontConstants).Assembly.GetName().Version!.ToString(3);
        Assert.Equal($"dotnet add package AtomUI.Fonts.JetBrainsMono --version {version}", overview.CliCommand);
        Assert.Contains(".WithJetBrainsMonoFont()", overview.RegistrationSnippet);
        Assert.True(AssetLoader.Exists(new Uri("avares://FontsGallery/Assets/Notices/AtomUI.Fonts.JetBrainsMono.txt")));

        using var preview = new FontPreviewViewModel { SelectedFont = mono, PreviewText = "0 中" };
        preview.SelectedFace = mono.Faces.Single(face => face.Weight == 700 && face.Style == FontStyle.Italic);
        Assert.Equal(JetBrainsMonoFontConstants.FontFamily, preview.PreviewFontFamily.ToString());
        Assert.Equal(FontStyle.Italic, preview.PreviewStyle);
        Assert.Equal(FontWeight.Bold, preview.PreviewWeight);
        Assert.Equal(1, preview.MissingGlyphCount);
        Assert.Contains("U+4E2D", preview.MissingGlyphReport);

        preview.SelectedFont = inter;
        Assert.Equal(FontStyle.Normal, preview.PreviewStyle);
        Assert.Equal(FontWeight.Bold, preview.PreviewWeight);
    }
}
