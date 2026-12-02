using AtomUI.Fonts.Shared;
using Avalonia;

namespace AtomUI.Fonts.AlibabaSans;

/// <summary>
/// Extension methods that add the <see cref="AlibabaSansFontCollection" /> fonts to an Avalonia application
/// through its <see cref="AppBuilder" />.
/// </summary>
public static class AppBuilderExtension
{
    private static readonly Uri FontKey = new(AlibabaSansFontConstants.CollectionUri, UriKind.Absolute);

    /// <summary>
    /// Registers the Alibaba Sans font collection with the application's font manager under the key
    /// <see cref="AlibabaSansFontConstants.CollectionUri" />. The registration runs when the application is set up and
    /// happens at most once per font manager, so the method is safe to call from more than one place.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="appBuilder" /> is <see langword="null" />.
    /// </exception>
    public static AppBuilder WithAlibabaSansFont(this AppBuilder appBuilder)
    {
        ArgumentNullException.ThrowIfNull(appBuilder);
        return appBuilder.ConfigureFonts(static fontManager => FontCollectionRegistration.EnsureRegistered(
            fontManager, FontKey, static () => new AlibabaSansFontCollection()));
    }
}
