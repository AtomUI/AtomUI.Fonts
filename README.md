# AtomUI.Fonts

[简体中文](README-zh-CN.md)

![AtomUI Fonts](gallery/FontsGallery/Assets/atomui-fonts-banner.webp)

AtomUI.Fonts is a collection of embedded font packages for Avalonia applications. Each font family is built as a separate NuGet package with an AppBuilder registration method for Avalonia and AtomUI hosts. Fonts Gallery is the desktop application for inspecting the packaged fonts.

## Font families

| Family | Package ID | Included weights |
|---|---|---|
| Alibaba Sans | `AtomUI.Fonts.AlibabaSans` | 300, 400, 500, 700, 800, 900 |
| Alibaba PuHuiTi 3.0 | `AtomUI.Fonts.AlibabaPuHuiTi` | 400 (55 Regular) |
| Inter | `AtomUI.Fonts.Inter` | 400, 500, 600, 700 |
| JetBrains Mono | `AtomUI.Fonts.JetBrainsMono` | 400, 500, 600, 700 upright · 400, 700 italic |

The manifests record the original versions, sources, and included font files. [Alibaba Sans](src/AtomUI.Fonts.AlibabaSans/font-manifest.json) · [Alibaba PuHuiTi](src/AtomUI.Fonts.AlibabaPuHuiTi/font-manifest.json) · [Inter](src/AtomUI.Fonts.Inter/font-manifest.json) · [JetBrains Mono](src/AtomUI.Fonts.JetBrainsMono/font-manifest.json)

## Application setup

Font-family packages built from this checkout depend on Avalonia and `AtomUI.Fonts.Shared`. The public `6.3.1` family packages depend on `AtomUI.Core`. Use a project reference for the setup below, or build a matching set of packages for a local NuGet feed. [NuGet package metadata](https://www.nuget.org/packages/AtomUI.Fonts.AlibabaPuHuiTi/6.3.1) · [Local package builds](docs/engineering.md#候选包检查)

With an `AtomUI.Fonts` checkout beside your application project directory, run the following command from the application project directory.

```sh
dotnet add reference ../AtomUI.Fonts/src/AtomUI.Fonts.AlibabaPuHuiTi/AtomUI.Fonts.AlibabaPuHuiTi.csproj
```

Add the font registration to the application's existing AppBuilder chain.

```csharp
using AtomUI.Fonts.AlibabaPuHuiTi;
using Avalonia;

AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .WithAlibabaPuHuiTiFont()
    .StartWithClassicDesktopLifetime(args);
```

Use the full family URI in AXAML.

```xml
<TextBlock FontFamily="fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0"
           Text="Hello, Avalonia" />
```

In an AtomUI application, put the same registration before `UseAtomUI()`. The usage guide lists both family URIs and registration methods. [Application usage](docs/usage.md)

## Fonts Gallery

Fonts Gallery provides a searchable font catalog, live specimens with configurable text, weight, size and line height, and glyph coverage for the selected font. It also displays family URIs, original font versions, and source notices.

Run the desktop application from the repository root with the SDK specified in `global.json`.

```sh
dotnet run --project gallery/FontsGallery.Desktop -f net10.0
```

## Documentation

| Document | Contents |
|---|---|
| [Usage](docs/usage.md) | Avalonia and AtomUI registration, family URIs, and Gallery setup. |
| [Architecture](docs/architecture.md) | Package boundaries, embedded asset resolution, and registration lifecycle. |
| [Engineering](docs/engineering.md) | Build, test, package validation, and release workflow. |
| [Custom font library engineering standard](docs/custom-font-library-engineering.md) | Project structure and verification for new font libraries and families. |

## Font acknowledgments

We thank the font providers for making the original typefaces available.

- **Alibaba (China) Co., Ltd.** — Alibaba Sans and Alibaba PuHuiTi 3.0. [Alibaba Fonts](https://fonts.alibabagroup.com/)
- **The Inter Project Authors** — Inter. [Inter project](https://rsms.me/inter/)
- **JetBrains s.r.o.** — JetBrains Mono. [JetBrains Mono project](https://github.com/JetBrains/JetBrainsMono)

## Licensing

The wrapper code is licensed under the LGPL 3.0 terms in the repository license. Alibaba PuHuiTi 3.0 includes its original legal notice. Inter and JetBrains Mono include their SIL Open Font License 1.1 texts. The Alibaba Sans source notice records provenance, and its applicable original license is still under verification. [Code license](LICENSE) · [PuHuiTi legal notice](src/AtomUI.Fonts.AlibabaPuHuiTi/FONT-LICENSE.txt) · [Sans source notice](src/AtomUI.Fonts.AlibabaSans/FONT-NOTICE.txt) · [Inter license](src/AtomUI.Fonts.Inter/FONT-LICENSE.txt) · [JetBrains Mono license](src/AtomUI.Fonts.JetBrainsMono/FONT-LICENSE.txt)
