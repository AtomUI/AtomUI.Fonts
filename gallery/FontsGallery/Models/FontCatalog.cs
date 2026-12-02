using System.Text;
using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;
using Avalonia.Media;

namespace FontsGallery.Models;

public enum FontWritingSystem
{
    Latin,
    Han
}

public sealed record FontFaceDescriptor(string Name, int Weight, FontStyle Style = FontStyle.Normal)
{
    public FontWeight FontWeight => (FontWeight)Weight;

    public override string ToString() => $"{Name} · {Weight}";
}

public sealed record FontDescriptor(
    string PackageId,
    string FamilyName,
    string FamilyUri,
    string SourceVersion,
    string SourceUrl,
    IReadOnlyList<FontFaceDescriptor> Faces,
    string LicenseStatus = "unverified",
    FontWritingSystem WritingSystem = FontWritingSystem.Latin,
    string Specimen = "Aa",
    string SearchAliases = "",
    bool IsFeatured = false,
    string? RegistrationMethod = null)
{
    public string CollectionUri => FamilyUri.Split('#')[0];
    public string AssetUri => $"avares://{PackageId}/Assets";
    public FontFamily PreviewFamily => new(FamilyUri);
    public string VariantSummary => string.Join(" · ", Faces);
    public string RegisterMethod => RegistrationMethod ?? $"With{PackageId[(PackageId.LastIndexOf('.') + 1)..]}Font";
    public bool HasOriginalNotice => LicenseStatus == "source-recorded";
    public FontFaceDescriptor RegularFace => Faces.FirstOrDefault(face => face.Weight == 400 && face.Style == FontStyle.Normal) ?? Faces[0];

    public bool Matches(string query)
    {
        var index = $"{FamilyName} {PackageId} {SearchAliases}".Normalize(NormalizationForm.FormKC);
        return query.Normalize(NormalizationForm.FormKC)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .All(word => index.Contains(word, StringComparison.OrdinalIgnoreCase));
    }

    public override string ToString() => FamilyName;
}

public static class FontCatalog
{
    public static IReadOnlyList<FontDescriptor> All { get; } = Array.AsReadOnly(new[]
    {
        new FontDescriptor("AtomUI.Fonts.AlibabaSans", "Alibaba Sans", "fonts:AlibabaSans#Alibaba Sans",
            "Version 1.02", "https://fonts.alibabagroup.com/", Array.AsReadOnly(new[]
            {
                new FontFaceDescriptor("Light", 300), new FontFaceDescriptor("Regular", 400),
                new FontFaceDescriptor("Medium", 500), new FontFaceDescriptor("Bold", 700),
                new FontFaceDescriptor("Heavy", 800), new FontFaceDescriptor("Black", 900)
            }), SearchAliases: "阿里巴巴 Sans AlibabaSans", IsFeatured: true),
        new FontDescriptor("AtomUI.Fonts.AlibabaPuHuiTi", "Alibaba PuHuiTi 3.0", "fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0",
            "Version 3.01", "https://fonts.alibabagroup.com/", Array.AsReadOnly(new[] { new FontFaceDescriptor("55 Regular", 400) }),
            LicenseStatus: "source-recorded", WritingSystem: FontWritingSystem.Han, Specimen: "普惠",
            SearchAliases: "阿里巴巴普惠体 普惠体 PuHuiTi AlibabaPuHuiTi", IsFeatured: true),
        new FontDescriptor("AtomUI.Fonts.Inter", InterFontConstants.FamilyName, InterFontConstants.FontFamily,
            "Version 4.001;git-9221beed3", "https://github.com/rsms/inter/releases/tag/v4.1", Array.AsReadOnly(new[]
            {
                new FontFaceDescriptor("Regular", 400), new FontFaceDescriptor("Medium", 500),
                new FontFaceDescriptor("SemiBold", 600), new FontFaceDescriptor("Bold", 700)
            }), LicenseStatus: "source-recorded", RegistrationMethod: nameof(AtomUI.Fonts.Inter.AppBuilderExtension.WithAtomUIInterFont)),
        new FontDescriptor("AtomUI.Fonts.JetBrainsMono", JetBrainsMonoFontConstants.FamilyName, JetBrainsMonoFontConstants.FontFamily,
            "Version 2.304; ttfautohint (v1.8.4.7-5d5b)", "https://github.com/JetBrains/JetBrainsMono/releases/tag/v2.304",
            Array.AsReadOnly(new[]
            {
                new FontFaceDescriptor("Regular", 400), new FontFaceDescriptor("Medium", 500),
                new FontFaceDescriptor("SemiBold", 600), new FontFaceDescriptor("Bold", 700),
                new FontFaceDescriptor("Italic", 400, FontStyle.Italic), new FontFaceDescriptor("Bold Italic", 700, FontStyle.Italic)
            }), LicenseStatus: "source-recorded", Specimen: "{ }", SearchAliases: "JetBrainsMono monospace 等宽 编程")
    });
}
