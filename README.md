# AtomUI.Fonts

Embedded font-family packages for Avalonia, with a desktop Fonts Gallery. Each family can be installed independently. The shared package provides font registration helpers.

| Package | Family |
|---|---|
| `AtomUI.Fonts.AlibabaSans` | Alibaba Sans |
| `AtomUI.Fonts.AlibabaPuHuiTi` | Alibaba PuHuiTi 3.0 |

## Quick start

```sh
dotnet add package AtomUI.Fonts.AlibabaPuHuiTi
```

```csharp
using AtomUI.Fonts.AlibabaPuHuiTi;
using Avalonia;

AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .WithAlibabaPuHuiTiFont()
    .StartWithClassicDesktopLifetime(args);
```

```xml
<TextBlock FontFamily="fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0" Text="Hello, Avalonia" />
```

See [Usage](docs/usage.md) for AtomUI setup and running the Gallery. See [Architecture](docs/architecture.md), [Engineering](docs/engineering.md), and the [Custom font library engineering standard](docs/custom-font-library-engineering.md) for project design and maintenance. [中文说明](README-zh-CN.md)

Font provenance, license records, and available faces are recorded per family. The repository [LICENSE](LICENSE) covers the wrapper code. [Alibaba Sans manifest](src/AtomUI.Fonts.AlibabaSans/font-manifest.json) · [Alibaba PuHuiTi manifest](src/AtomUI.Fonts.AlibabaPuHuiTi/font-manifest.json)
