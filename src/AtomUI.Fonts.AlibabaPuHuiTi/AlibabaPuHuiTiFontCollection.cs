using Avalonia.Media.Fonts;

namespace AtomUI.Fonts.AlibabaPuHuiTi;

/// <summary>
/// The Alibaba PuHuiTi 3.0 fonts that are embedded in this assembly, served under the font key
/// <see cref="AlibabaPuHuiTiFontConstants.CollectionUri" /> from the assembly's <c>Assets</c> location.
/// </summary>
public sealed class AlibabaPuHuiTiFontCollection : EmbeddedFontCollection
{
    /// <summary>
    /// Initializes the collection over the <c>Assets</c> fonts of this assembly.
    /// </summary>
    public AlibabaPuHuiTiFontCollection()
        : base(new Uri(AlibabaPuHuiTiFontConstants.CollectionUri, UriKind.Absolute),
               new Uri("avares://AtomUI.Fonts.AlibabaPuHuiTi/Assets", UriKind.Absolute))
    {
    }
}
