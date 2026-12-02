using AtomUI.Fonts.Shared;
using Avalonia;

namespace AtomUI.Fonts.JetBrainsMono;

/// <summary>
/// Configures Avalonia applications to use the embedded JetBrains Mono font collection.
/// </summary>
public static class AppBuilderExtension
{
    private static readonly Uri FontKey = new(JetBrainsMonoFontConstants.CollectionUri, UriKind.Absolute);

    /// <summary>
    /// Registers the embedded JetBrains Mono collection once per font manager when the application is set up.
    /// </summary>
    /// <param name="appBuilder">The application builder to configure.</param>
    /// <returns>The same application builder.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="appBuilder" /> is null.</exception>
    public static AppBuilder WithJetBrainsMonoFont(this AppBuilder appBuilder)
    {
        ArgumentNullException.ThrowIfNull(appBuilder);
        return appBuilder.ConfigureFonts(static fontManager => FontCollectionRegistration.EnsureRegistered(
            fontManager, FontKey, static () => new JetBrainsMonoFontCollection()));
    }
}
