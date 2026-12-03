# AtomUI.Fonts.AlibabaPuHuiTi

Embedded Alibaba PuHuiTi 3.0 fonts for Avalonia applications. NuGet restores Avalonia and `AtomUI.Fonts.Shared` as dependencies.

```csharp
using AtomUI.Fonts.AlibabaPuHuiTi;

AppBuilder.Configure<App>()
    .WithFontAlibabaPuHuiTi()
    .UsePlatformDetect()
    .StartWithClassicDesktopLifetime(args);
```

```xml
<TextBlock FontFamily="fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0" Text="Hello Avalonia · 字体预览" />
```

Set a control's `FontFamily` or your application's default family to use the registered font. `WithFontAlibabaPuHuiTi()` registers once per font manager, so calling it from several places is safe.

The package follows the AtomUI font extension specification. Its entire public surface is `AlibabaPuHuiTiFontCollection`, `AlibabaPuHuiTiFontConstants` and `AppBuilderExtension.WithFontAlibabaPuHuiTi`.

## Upgrading from 6.3.1

Replace `WithAlibabaPuHuiTiFont()` with `WithFontAlibabaPuHuiTi()` on the `AppBuilder` chain. If you use `UseAlibabaPuHuiTiFont()` in an `IAtomUIBuilder` callback, move font registration to the `AppBuilder` chain before `UseAtomUI()`. Rebuild against the new package. The font collection class is now sealed.

Included faces and original file hashes are listed in `font-manifest.json`. `LICENSE` covers the wrapper code, and `FONT-LICENSE.txt` contains the original font terms. [Alibaba Fonts](https://fonts.alibabagroup.com/)
