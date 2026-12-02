namespace AtomUI.Fonts.Inter;

/// <summary>
/// Identifies the embedded Inter font family in Avalonia.
/// </summary>
public static class InterFontConstants
{
    /// <summary>The URI of the embedded font collection.</summary>
    public const string CollectionUri = "fonts:AtomUIInter";

    /// <summary>The family name stored in the font files.</summary>
    public const string FamilyName = "Inter";

    /// <summary>The full font family URI to use in Avalonia markup and code.</summary>
    public const string FontFamily = CollectionUri + "#" + FamilyName;
}
