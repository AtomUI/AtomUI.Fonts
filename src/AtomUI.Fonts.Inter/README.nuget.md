# AtomUI.Fonts.Inter

Inter for Avalonia and AtomUI applications. The package embeds four unmodified static faces from the Inter 4.1 release: Regular (400), Medium (500), SemiBold (600), and Bold (700). NuGet restores Avalonia and `AtomUI.Fonts.Shared` as dependencies.

Register Inter on the application's `AppBuilder` before setup.

```csharp
using AtomUI.Fonts.Inter;
using Avalonia;

AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .WithAtomUIInterFont()
    .StartWithClassicDesktopLifetime(args);
```

```xml
<TextBlock FontFamily="fonts:AtomUIInter#Inter" Text="Hello, Inter" />
```

`WithAtomUIInterFont()` and `fonts:AtomUIInter#Inter` distinguish this package from the official `Avalonia.Fonts.Inter` package, which registers `fonts:Inter` via `WithInterFont()`.

When upgrading from 6.x, move `UseAtomUIInterFont()` calls from the AtomUI configuration callback to `WithAtomUIInterFont()` on the `AppBuilder` chain before `UseAtomUI`. Existing font family URIs and constants continue to work.

The wrapper code uses the repository license in `LICENSE`. The original fonts are distributed under SIL Open Font License 1.1. See `FONT-LICENSE.txt` and `font-manifest.json` for the license, upstream archive, and checksums. [Inter 4.1 release](https://github.com/rsms/inter/releases/tag/v4.1)
