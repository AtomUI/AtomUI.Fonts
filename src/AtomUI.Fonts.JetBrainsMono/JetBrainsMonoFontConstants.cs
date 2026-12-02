namespace AtomUI.Fonts.JetBrainsMono;

/// <summary>
/// Identifies the embedded JetBrains Mono font family in Avalonia.
/// </summary>
public static class JetBrainsMonoFontConstants
{
    /// <summary>The URI of the embedded font collection.</summary>
    public const string CollectionUri = "fonts:JetBrainsMono";

    /// <summary>The family name stored in the font files.</summary>
    public const string FamilyName = "JetBrains Mono";

    /// <summary>The full font family URI to use in Avalonia markup and code.</summary>
    public const string FontFamily = CollectionUri + "#" + FamilyName;
}
