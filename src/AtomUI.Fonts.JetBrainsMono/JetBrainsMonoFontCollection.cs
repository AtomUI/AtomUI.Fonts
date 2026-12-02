using Avalonia.Media.Fonts;

namespace AtomUI.Fonts.JetBrainsMono;

/// <summary>
/// Provides the static JetBrains Mono font faces embedded in this assembly.
/// </summary>
public sealed class JetBrainsMonoFontCollection : EmbeddedFontCollection
{
    /// <summary>Initializes the JetBrains Mono collection from the embedded font assets.</summary>
    public JetBrainsMonoFontCollection()
        : base(new Uri(JetBrainsMonoFontConstants.CollectionUri, UriKind.Absolute),
            new Uri("avares://AtomUI.Fonts.JetBrainsMono/Assets", UriKind.Absolute))
    {
    }
}
