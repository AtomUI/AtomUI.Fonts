using AtomUI.Fonts.Shared;
using Avalonia;

namespace AtomUI.Fonts.Inter;

/// <summary>
/// Configures Avalonia applications to use the embedded Inter font collection.
/// </summary>
public static class AppBuilderExtension
{
    private static readonly Uri FontKey = new(InterFontConstants.CollectionUri, UriKind.Absolute);

    /// <summary>
    /// Registers the embedded Inter collection once per font manager when the application is set up.
    /// </summary>
    /// <param name="appBuilder">The application builder to configure.</param>
    /// <returns>The same application builder.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="appBuilder" /> is null.</exception>
    public static AppBuilder WithAtomUIInterFont(this AppBuilder appBuilder)
    {
        ArgumentNullException.ThrowIfNull(appBuilder);
        return appBuilder.ConfigureFonts(static fontManager => FontCollectionRegistration.EnsureRegistered(
            fontManager, FontKey, static () => new InterFontCollection()));
    }
}
