namespace AtomUI.Fonts.AlibabaSans;

/// <summary>
/// Names under which the Alibaba Sans fonts of this package are referenced.
/// </summary>
public static class AlibabaSansFontConstants
{
    /// <summary>
    /// The font collection key served by <see cref="AlibabaSansFontCollection" />: the part before <c>#</c> in
    /// <see cref="FontFamily" />.
    /// </summary>
    public const string CollectionUri = "fonts:AlibabaSans";

    /// <summary>
    /// The bare family name of the Alibaba Sans font, as recorded in the fonts' internal metadata.
    /// </summary>
    public const string FamilyName = "Alibaba Sans";

    /// <summary>
    /// The font family of the Alibaba Sans fonts embedded in this package: <see cref="CollectionUri" />, a <c>#</c> and
    /// <see cref="FamilyName" />. The value can be one entry of a comma-separated fallback list.
    /// </summary>
    public const string FontFamily = "fonts:AlibabaSans#Alibaba Sans";
}
