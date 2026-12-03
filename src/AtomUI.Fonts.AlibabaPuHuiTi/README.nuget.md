# AtomUI.Fonts.AlibabaPuHuiTi

Embedded Alibaba PuHuiTi 3.0 fonts for Avalonia applications. The package depends on Avalonia only; no system font installation is needed.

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

Included faces and original file hashes are listed in font-manifest.json. Wrapper code is covered by LICENSE; the original font files remain governed by FONT-LICENSE.txt. See https://fonts.alibabagroup.com/ for the font source.
