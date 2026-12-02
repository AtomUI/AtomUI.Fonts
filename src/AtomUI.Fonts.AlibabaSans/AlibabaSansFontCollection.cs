using Avalonia.Media.Fonts;

namespace AtomUI.Fonts.AlibabaSans;

/// <summary>
/// The Alibaba Sans fonts that are embedded in this assembly, served under the font key
/// <see cref="AlibabaSansFontConstants.CollectionUri" /> from the assembly's <c>Assets</c> location.
/// </summary>
public sealed class AlibabaSansFontCollection : EmbeddedFontCollection
{
    /// <summary>
    /// Initializes the collection over the <c>Assets</c> fonts of this assembly.
    /// </summary>
    public AlibabaSansFontCollection()
        : base(new Uri(AlibabaSansFontConstants.CollectionUri, UriKind.Absolute),
               new Uri("avares://AtomUI.Fonts.AlibabaSans/Assets", UriKind.Absolute))
    {
    }
}
