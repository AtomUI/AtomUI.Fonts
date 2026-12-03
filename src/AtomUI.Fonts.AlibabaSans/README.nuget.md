# AtomUI.Fonts.AlibabaSans

Embedded Alibaba Sans fonts for Avalonia applications. The package depends on Avalonia only; no system font installation is needed.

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

Included faces and original file hashes are listed in font-manifest.json. Wrapper code is covered by LICENSE; font provenance is recorded in FONT-NOTICE.txt; the applicable original Sans license notice is still pending verification, and a new publication is blocked until it is recorded. See https://fonts.alibabagroup.com/ for the font source.
