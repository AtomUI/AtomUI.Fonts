# AtomUI.Fonts.JetBrainsMono

JetBrains Mono for Avalonia and AtomUI applications. This package embeds six unmodified static faces from JetBrains Mono 2.304. Regular, Medium, SemiBold, and Bold are upright. Regular and Bold also have Italic faces. NuGet restores Avalonia and `AtomUI.Fonts.Shared` as dependencies.

Register JetBrains Mono on the application's `AppBuilder` before setup.

```csharp
using AtomUI.Fonts.JetBrainsMono;
using Avalonia;

AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .WithFontJetBrainsMono()
    .StartWithClassicDesktopLifetime(args);
```

```xml
<TextBlock FontFamily="fonts:JetBrainsMono#JetBrains Mono" Text="var value = 42;" />
```

When upgrading, use `WithFontJetBrainsMono()` on the `AppBuilder` chain before `UseAtomUI`. Move any older `UseJetBrainsMonoFont()` call out of the AtomUI configuration callback. Existing font family URIs and constants continue to work.

The wrapper code uses the repository license in `LICENSE`. The original fonts are distributed under SIL Open Font License 1.1. See `FONT-LICENSE.txt` and `font-manifest.json` for the license, upstream archive, and checksums. [JetBrains Mono 2.304 release](https://github.com/JetBrains/JetBrainsMono/releases/tag/v2.304)
