using System.Runtime.CompilerServices;
using Avalonia.Media;
using Avalonia.Media.Fonts;

namespace AtomUI.Fonts.Shared;

/// <summary>
/// Adds font collections to a <see cref="FontManager" /> at most once per key.
/// </summary>
/// <remarks>
/// The record covers calls made through this helper. The manager owns its record for the duration of its lifetime.
/// </remarks>
public static class FontCollectionRegistration
{
    private static readonly ConditionalWeakTable<FontManager, HashSet<Uri>> RegisteredManagers = new();

    /// <summary>
    /// Registers a collection unless this helper has already registered the key with the specified manager.
    /// </summary>
    /// <param name="fontManager">The manager receiving the collection.</param>
    /// <param name="key">The collection's absolute fonts URI.</param>
    /// <param name="factory">Creates a fresh collection when registration is needed.</param>
    /// <exception cref="ArgumentNullException">An argument is null.</exception>
    /// <exception cref="ArgumentException">The key is not an absolute fonts URI or differs from the collection key.</exception>
    /// <exception cref="InvalidOperationException">The factory returned null.</exception>
    public static void EnsureRegistered(FontManager fontManager, Uri key, Func<IFontCollection> factory)
    {
        ArgumentNullException.ThrowIfNull(fontManager);
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(factory);
        if (!key.IsAbsoluteUri || key.Scheme != FontManager.FontCollectionScheme)
        {
            throw new ArgumentException("The font collection key must be an absolute fonts URI.", nameof(key));
        }

        var registered = RegisteredManagers.GetValue(fontManager, static _ => []);
        lock (registered)
        {
            if (registered.Contains(key))
            {
                return;
            }

            var collection = factory() ?? throw new InvalidOperationException("The font collection factory returned null.");
            try
            {
                if (collection.Key != key)
                {
                    throw new ArgumentException("The key does not match the collection key.", nameof(key));
                }

                fontManager.AddFontCollection(collection);
            }
            catch
            {
                collection.Dispose();
                throw;
            }

            registered.Add(key);
        }
    }
}
