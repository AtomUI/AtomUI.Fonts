using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using AtomUI.Fonts.AlibabaPuHuiTi;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;
using AtomUI.Fonts.Shared;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Fonts;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace AtomUI.Fonts.Tests;

internal sealed class FontProbeApplication : Application
{
    public GlyphTypeface? FirstSans { get; set; }

    public GlyphTypeface? FirstPuHuiTi { get; set; }

    public GlyphTypeface? FirstInter { get; set; }

    public GlyphTypeface? FirstJetBrainsMono { get; set; }

    public FontFamily? DefaultFamilyBeforeRegistration { get; set; }

    public FontFamily? DefaultFamilyAfterRegistration { get; set; }
}

internal static class FontManagerFixture
{
    public static readonly Typeface SansTypeface = new(AlibabaSansFontConstants.FontFamily);

    public static readonly Typeface PuHuiTiTypeface = new(AlibabaPuHuiTiFontConstants.FontFamily);

    public static readonly Typeface InterTypeface = new(InterFontConstants.FontFamily);

    public static readonly Typeface JetBrainsMonoTypeface = new(JetBrainsMonoFontConstants.FontFamily, FontStyle.Italic, FontWeight.Bold);

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<FontProbeApplication>().UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .WithInterFont()
            .ConfigureFonts(static manager =>
                ((FontProbeApplication)Application.Current!).DefaultFamilyBeforeRegistration = manager.DefaultFontFamily)
            .WithAlibabaSansFont()
            .ConfigureFonts(static manager =>
            {
                manager.TryGetGlyphTypeface(SansTypeface, out var face);
                ((FontProbeApplication)Application.Current!).FirstSans = face;
            })
            .WithAlibabaSansFont()
            .WithAlibabaPuHuiTiFont()
            .ConfigureFonts(static manager =>
            {
                manager.TryGetGlyphTypeface(PuHuiTiTypeface, out var face);
                ((FontProbeApplication)Application.Current!).FirstPuHuiTi = face;
            })
            .WithAlibabaPuHuiTiFont()
            .WithAtomUIInterFont()
            .ConfigureFonts(static manager =>
            {
                manager.TryGetGlyphTypeface(InterTypeface, out var face);
                ((FontProbeApplication)Application.Current!).FirstInter = face;
            })
            .WithAtomUIInterFont()
            .WithJetBrainsMonoFont()
            .ConfigureFonts(static manager =>
            {
                manager.TryGetGlyphTypeface(JetBrainsMonoTypeface, out var face);
                ((FontProbeApplication)Application.Current!).FirstJetBrainsMono = face;
            })
            .WithJetBrainsMonoFont()
            .ConfigureFonts(static manager =>
                ((FontProbeApplication)Application.Current!).DefaultFamilyAfterRegistration = manager.DefaultFontFamily);
}

public class FontContractTests
{
    private const string PackagePrefix = "AtomUI.Fonts.";
    private const string SharedPackage = "AtomUI.Fonts.Shared";
    private const string InterPackage = "AtomUI.Fonts.Inter";
    private const string JetBrainsMonoPackage = "AtomUI.Fonts.JetBrainsMono";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static TheoryData<string, char> Packages() => new()
    {
        { "AtomUI.Fonts.AlibabaSans", 'A' },
        { "AtomUI.Fonts.AlibabaPuHuiTi", '中' },
        { InterPackage, 'A' },
        { JetBrainsMonoPackage, '0' }
    };

    public static TheoryData<string> PackageIds() => new()
    {
        "AtomUI.Fonts.AlibabaSans",
        "AtomUI.Fonts.AlibabaPuHuiTi",
        InterPackage,
        JetBrainsMonoPackage
    };

    [Fact]
    public Task Registration_makes_each_family_resolvable_through_the_font_manager() =>
        WithFontManager(manager =>
        {
            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.SansTypeface, out var sans));
            Assert.Equal(AlibabaSansFontConstants.FamilyName, ReadFamilyName(sans!));
            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.PuHuiTiTypeface, out var puHuiTi));
            Assert.Equal(AlibabaPuHuiTiFontConstants.FamilyName, ReadFamilyName(puHuiTi!));
            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.InterTypeface, out var inter));
            Assert.Equal(InterFontConstants.FamilyName, ReadFamilyName(inter!));
            Assert.True(manager.TryGetGlyphTypeface(new Typeface("fonts:Inter#Inter"), out var avaloniaInter));
            Assert.Equal("Inter", ReadFamilyName(avaloniaInter!));
            Assert.NotSame(inter, avaloniaInter);
            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.JetBrainsMonoTypeface, out var jetBrainsMono));
            Assert.Equal(JetBrainsMonoFontConstants.FamilyName, ReadFamilyName(jetBrainsMono!));
            Assert.Equal(FontStyle.Italic, jetBrainsMono!.Style);
            Assert.Equal(FontWeight.Bold, jetBrainsMono.Weight);
        }, typeof(FontManagerFixture));

    [Fact]
    public Task Repeated_registration_keeps_the_registered_collection() =>
        WithFontManager(manager =>
        {
            var application = Assert.IsType<FontProbeApplication>(Application.Current);
            Assert.NotNull(application.FirstSans);
            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.SansTypeface, out var sans));
            Assert.Same(application.FirstSans, sans);
            Assert.NotNull(application.FirstPuHuiTi);
            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.PuHuiTiTypeface, out var puHuiTi));
            Assert.Same(application.FirstPuHuiTi, puHuiTi);
            Assert.NotNull(application.FirstInter);
            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.InterTypeface, out var inter));
            Assert.Same(application.FirstInter, inter);
            Assert.NotNull(application.FirstJetBrainsMono);
            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.JetBrainsMonoTypeface, out var jetBrainsMono));
            Assert.Same(application.FirstJetBrainsMono, jetBrainsMono);
        }, typeof(FontManagerFixture));

    [Fact]
    public Task Registration_does_not_change_the_default_font_family() =>
        WithFontManager(_ =>
        {
            var application = Assert.IsType<FontProbeApplication>(Application.Current);
            Assert.Equal(application.DefaultFamilyBeforeRegistration?.ToString(),
                application.DefaultFamilyAfterRegistration?.ToString());
        }, typeof(FontManagerFixture));

    [Fact]
    public void Registration_is_deferred_to_setup_and_rejects_a_null_builder()
    {
        var builder = AppBuilder.Configure<Application>();
        Assert.Same(builder, builder.WithAlibabaSansFont());
        Assert.Same(builder, builder.WithAlibabaPuHuiTiFont());
        Assert.Same(builder, builder.WithAtomUIInterFont());
        Assert.Same(builder, builder.WithJetBrainsMonoFont());
        Assert.Throws<ArgumentNullException>(() => AlibabaSans.AppBuilderExtension.WithAlibabaSansFont(null!));
        Assert.Throws<ArgumentNullException>(() => AlibabaPuHuiTi.AppBuilderExtension.WithAlibabaPuHuiTiFont(null!));
        Assert.Throws<ArgumentNullException>(() => Inter.AppBuilderExtension.WithAtomUIInterFont(null!));
        Assert.Throws<ArgumentNullException>(() => JetBrainsMono.AppBuilderExtension.WithJetBrainsMonoFont(null!));
    }

    [Theory]
    [MemberData(nameof(Packages))]
    public Task Original_faces_match_the_manifest(string packageId, char probe) =>
        WithFontManager(_ =>
        {
            var manifestFaces = ReadManifestFaces(packageId);
            var familyName = Constant(packageId, "FamilyName");
            using var collection = new EmbeddedFontCollection(new Uri(Constant(packageId, "CollectionUri"), UriKind.Absolute),
                new Uri($"avares://{packageId}/Assets", UriKind.Absolute));
            Assert.True(collection.TryGetFamilyTypefaces(familyName, out var faces));
            Assert.Equal(manifestFaces.GetArrayLength(), faces.Count);
            foreach (var entry in manifestFaces.EnumerateArray())
            {
                var style = Enum.Parse<FontStyle>(entry.GetProperty("style").GetString()!);
                var weight = (FontWeight)entry.GetProperty("weight").GetInt32();
                Assert.Single(faces, face => face.Style == style && face.Weight == weight);
                Assert.True(collection.TryGetGlyphTypeface(familyName, style, weight, FontStretch.Normal, out var resolved));
                Assert.Equal(style, resolved!.Style);
                Assert.Equal(weight, resolved.Weight);
                Assert.Equal(familyName, ReadFamilyName(resolved));
                Assert.True(resolved.CharacterToGlyphMap.GetGlyph(probe) != 0, $"{familyName} {style} {weight} must draw '{probe}'");
            }
        });

    [Theory]
    [MemberData(nameof(PackageIds))]
    public void Font_package_references_only_shared_from_atomui(string packageId)
    {
        var references = Assembly.Load(packageId).GetReferencedAssemblies();
        var atomUiReference = Assert.Single(references, reference => reference.Name!.StartsWith("AtomUI", StringComparison.Ordinal));
        Assert.Equal(SharedPackage, atomUiReference.Name);
        Assert.Contains(references, reference => reference.Name == "Avalonia.Base");
    }

    [Theory]
    [MemberData(nameof(PackageIds))]
    public void Public_surface_is_exactly_the_contract(string packageId)
    {
        var family = Family(packageId);
        var assembly = Assembly.Load(packageId);
        Assert.Equal(packageId, assembly.GetName().Name);

        string[] expectedTypes = [$"AppBuilderExtension", $"{family}FontCollection", $"{family}FontConstants"];
        var exported = assembly.GetExportedTypes();
        Assert.Equal(expectedTypes.Order(StringComparer.Ordinal),
            exported.Select(type => type.Name!).OrderBy(name => name, StringComparer.Ordinal));
        Assert.All(exported, type => Assert.Equal(packageId, type.Namespace));

        var collection = ContractType(packageId, $"{family}FontCollection");
        Assert.True(collection.IsSealed && collection.IsPublic && !collection.IsAbstract);
        Assert.Equal(typeof(EmbeddedFontCollection), collection.BaseType);
        var constructor = Assert.Single(collection.GetConstructors());
        Assert.Empty(constructor.GetParameters());

        var constants = ContractType(packageId, $"{family}FontConstants");
        Assert.True(constants.IsAbstract && constants.IsSealed);
        var fields = constants.GetFields(BindingFlags.Public | BindingFlags.Static);
        string[] expectedFields = ["CollectionUri", "FamilyName", "FontFamily"];
        Assert.Equal(expectedFields, fields.Select(field => field.Name).OrderBy(name => name, StringComparer.Ordinal));
        Assert.All(fields, field =>
        {
            Assert.True(field.IsLiteral);
            Assert.Equal(typeof(string), field.FieldType);
        });
        Assert.Equal($"{Constant(packageId, "CollectionUri")}#{Constant(packageId, "FamilyName")}",
            Constant(packageId, "FontFamily"));

        var extension = ContractType(packageId, "AppBuilderExtension");
        Assert.True(extension.IsAbstract && extension.IsSealed);
        var method = Assert.Single(extension.GetMethods(BindingFlags.Public | BindingFlags.Static));
        Assert.Equal(packageId == InterPackage ? "WithAtomUIInterFont" : $"With{family}Font", method.Name);
        Assert.Equal(typeof(AppBuilder), method.ReturnType);
        var parameter = Assert.Single(method.GetParameters());
        Assert.Equal(typeof(AppBuilder), parameter.ParameterType);
        Assert.True(method.IsDefined(typeof(ExtensionAttribute)));
    }

    [Fact]
    public void Shared_package_exposes_only_the_guard_and_has_no_atomui_framework_references()
    {
        var assembly = typeof(FontCollectionRegistration).Assembly;
        Assert.Equal(SharedPackage, assembly.GetName().Name);
        Assert.Equal(SharedPackage, typeof(FontCollectionRegistration).Namespace);
        Assert.Equal(typeof(FontCollectionRegistration), Assert.Single(assembly.GetExportedTypes()));
        var references = assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(references, reference => reference.Name!.StartsWith("AtomUI", StringComparison.Ordinal));
        Assert.Contains(references, reference => reference.Name == "Avalonia.Base");
        Assert.Empty(assembly.GetManifestResourceNames());
    }

    [Fact]
    public void Release_manifest_packages_have_contract_probes()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "release-packages.json")));
        var packageIds = manifest.RootElement.GetProperty("packages").EnumerateArray()
            .Select(entry => entry.GetProperty("id").GetString());
        string[] covered = [SharedPackage, "AtomUI.Fonts.AlibabaSans", "AtomUI.Fonts.AlibabaPuHuiTi", InterPackage, JetBrainsMonoPackage];
        Assert.Equal(covered.Order(StringComparer.Ordinal), packageIds.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Shared_registration_is_isolated_by_manager_and_key()
    {
        FontManager? previous = null;
        for (var attempt = 0; attempt < 2; attempt++)
        {
            await WithFontManager(manager =>
            {
                Assert.NotSame(previous, manager);
                previous = manager;
                var sansKey = new Uri(AlibabaSansFontConstants.CollectionUri);
                var puHuiTiKey = new Uri(AlibabaPuHuiTiFontConstants.CollectionUri);
                FontCollectionRegistration.EnsureRegistered(manager, sansKey, static () => new AlibabaSansFontCollection());
                FontCollectionRegistration.EnsureRegistered(manager, puHuiTiKey, static () => new AlibabaPuHuiTiFontCollection());

                Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.SansTypeface, out var sans));
                Assert.Equal(AlibabaSansFontConstants.FamilyName, ReadFamilyName(sans!));
                Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.PuHuiTiTypeface, out var puHuiTi));
                Assert.Equal(AlibabaPuHuiTiFontConstants.FamilyName, ReadFamilyName(puHuiTi!));
            });
        }
    }

    [Fact]
    public Task Shared_registration_creates_one_collection_when_called_concurrently() =>
        WithFontManager(manager =>
        {
            var key = new Uri(AlibabaSansFontConstants.CollectionUri);
            var calls = 0;
            Parallel.For(0, 16, _ => FontCollectionRegistration.EnsureRegistered(manager, key, () =>
            {
                Interlocked.Increment(ref calls);
                return new AlibabaSansFontCollection();
            }));

            Assert.Equal(1, calls);
            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.SansTypeface, out var typeface));
            Assert.Equal(AlibabaSansFontConstants.FamilyName, ReadFamilyName(typeface!));
        });

    [Fact]
    public Task Shared_registration_can_be_retried_after_a_failure() =>
        WithFontManager(manager =>
        {
            var key = new Uri(AlibabaSansFontConstants.CollectionUri);
            Assert.Throws<InvalidOperationException>(() => FontCollectionRegistration.EnsureRegistered(manager, key,
                static () => throw new InvalidOperationException("Collection creation failed")));
            Assert.Throws<ArgumentException>(() => FontCollectionRegistration.EnsureRegistered(manager, key,
                static () => new AlibabaPuHuiTiFontCollection()));
            Assert.Throws<InvalidOperationException>(() => FontCollectionRegistration.EnsureRegistered(manager, key,
                () => new FailingRegistrationCollection(key)));
            FontCollectionRegistration.EnsureRegistered(manager, key, static () => new AlibabaSansFontCollection());

            Assert.True(manager.TryGetGlyphTypeface(FontManagerFixture.SansTypeface, out var typeface));
            Assert.Equal(AlibabaSansFontConstants.FamilyName, ReadFamilyName(typeface!));
        });

    private sealed class FailingRegistrationCollection(Uri key)
        : EmbeddedFontCollection(key, new Uri("avares://AtomUI.Fonts.AlibabaSans/Assets"))
    {
        private bool _keyWasRead;

        public override Uri Key
        {
            get
            {
                if (_keyWasRead)
                {
                    throw new InvalidOperationException("FontManager could not read the collection key.");
                }

                _keyWasRead = true;
                return base.Key;
            }
        }
    }

    private static async Task WithFontManager(Action<FontManager> action, Type? entryPoint = null)
    {
        await using var session = HeadlessUnitTestSession.StartNew(entryPoint ?? typeof(SharedGuardTestApp));
        await session.Dispatch(() => action(FontManager.Current), TestContext.Current.CancellationToken);
    }

    public static class SharedGuardTestApp
    {
        public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<Application>().UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
    }

    private static string Family(string packageId) => packageId[PackagePrefix.Length..];

    private static string ReadFamilyName(GlyphTypeface face) =>
        string.IsNullOrEmpty(face.TypographicFamilyName) ? face.FamilyName : face.TypographicFamilyName;

    private static Type ContractType(string packageId, string name) =>
        Type.GetType($"{packageId}.{name}, {packageId}", throwOnError: true)!;

    private static string Constant(string packageId, string name) =>
        (string)ContractType(packageId, $"{Family(packageId)}FontConstants").GetField(name)!.GetRawConstantValue()!;

    private static JsonElement ReadManifestFaces(string packageId) =>
        JsonSerializer.Deserialize<JsonElement>(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Manifests", packageId, "font-manifest.json")),
            JsonOptions).GetProperty("faces");
}
