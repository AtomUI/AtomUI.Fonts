using Avalonia.Media.Fonts;

namespace AtomUI.Fonts.Inter;

/// <summary>
/// Provides the static Inter font faces embedded in this assembly.
/// </summary>
public sealed class InterFontCollection : EmbeddedFontCollection
{
    /// <summary>Initializes the Inter collection from the embedded font assets.</summary>
    public InterFontCollection()
        : base(new Uri(InterFontConstants.CollectionUri, UriKind.Absolute),
            new Uri("avares://AtomUI.Fonts.Inter/Assets", UriKind.Absolute))
    {
    }
}
