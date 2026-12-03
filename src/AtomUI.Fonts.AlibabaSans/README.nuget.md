# AtomUI.Fonts.AlibabaSans

Embedded Alibaba Sans fonts for Avalonia applications. NuGet restores Avalonia and `AtomUI.Fonts.Shared` as dependencies.

```csharp
using AtomUI.Fonts.AlibabaSans;

AppBuilder.Configure<App>()
    .WithFontAlibabaSans()
    .UsePlatformDetect()
    .StartWithClassicDesktopLifetime(args);
```

```xml
<TextBlock FontFamily="fonts:AlibabaSans#Alibaba Sans" Text="Hello Avalonia" />
```

Set a control's `FontFamily` or your application's default family to use the registered font. `WithFontAlibabaSans()` registers once per font manager, so calling it from several places is safe.

The package follows the AtomUI font extension specification. Its entire public surface is `AlibabaSansFontCollection`, `AlibabaSansFontConstants` and `AppBuilderExtension.WithFontAlibabaSans`.

## Upgrading from 6.3.1

Replace `WithAlibabaSansFont()` with `WithFontAlibabaSans()` on the `AppBuilder` chain. If you use `UseAlibabaSansFont()` in an `IAtomUIBuilder` callback, move font registration to the `AppBuilder` chain before `UseAtomUI()`. Rebuild against the new package. The font collection class is now sealed.

Included faces and original file hashes are listed in `font-manifest.json`. `LICENSE` covers the wrapper code, and `FONT-NOTICE.txt` records the font provenance. [Alibaba Fonts](https://fonts.alibabagroup.com/)
