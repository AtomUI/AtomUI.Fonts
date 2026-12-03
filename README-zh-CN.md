# AtomUI.Fonts

[English](README.md)

![AtomUI Fonts](gallery/FontsGallery/Assets/atomui-fonts-banner.webp)

AtomUI.Fonts 是面向 Avalonia 应用的内嵌字体包集合。每个字族独立打包，Avalonia 和 AtomUI 应用通过 AppBuilder 注册。Fonts Gallery 是用于查看和预览所收录字体的桌面应用。

## 收录字族

| 字族 | 包 ID | 收录字重 |
|---|---|---|
| Alibaba Sans | `AtomUI.Fonts.AlibabaSans` | 300、400、500、700、800、900 |
| 阿里巴巴普惠体 3.0 | `AtomUI.Fonts.AlibabaPuHuiTi` | 400（55 Regular） |
| Inter | `AtomUI.Fonts.Inter` | 400、500、600、700 |
| JetBrains Mono | `AtomUI.Fonts.JetBrainsMono` | 直立 400、500、600、700 · 斜体 400、700 |

字体清单记录原始版本、来源和实际收录的文件。 [Alibaba Sans 清单](src/AtomUI.Fonts.AlibabaSans/font-manifest.json) · [普惠体清单](src/AtomUI.Fonts.AlibabaPuHuiTi/font-manifest.json) · [Inter 清单](src/AtomUI.Fonts.Inter/font-manifest.json) · [JetBrains Mono 清单](src/AtomUI.Fonts.JetBrainsMono/font-manifest.json)

## 应用接入

当前源码构建的字族包依赖 Avalonia 和 `AtomUI.Fonts.Shared`。NuGet 公共源上的 `6.3.1` 字族包依赖 `AtomUI.Core`。接入当前源码时，可使用下面的项目引用，也可打包后通过本地 NuGet 源使用。 [NuGet 包元数据](https://www.nuget.org/packages/AtomUI.Fonts.AlibabaPuHuiTi/6.3.1) · [本地打包](docs/engineering.md#候选包检查)

将 `AtomUI.Fonts` 与应用项目目录放在同一父目录下，然后在应用项目目录执行以下命令。

```sh
dotnet add reference ../AtomUI.Fonts/src/AtomUI.Fonts.AlibabaPuHuiTi/AtomUI.Fonts.AlibabaPuHuiTi.csproj
```

在应用已有的 AppBuilder 链上注册字族。

```csharp
using AtomUI.Fonts.AlibabaPuHuiTi;
using Avalonia;

AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .WithFontAlibabaPuHuiTi()
    .StartWithClassicDesktopLifetime(args);
```

在 AXAML 中使用完整的字族 URI。

```xml
<TextBlock FontFamily="fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0"
           Text="你好，Avalonia" />
```

AtomUI 应用将同一个注册调用放在 `UseAtomUI()` 之前。两个字族的 URI 和注册方法见使用说明。 [应用使用说明](docs/usage.md)

## Fonts Gallery

Fonts Gallery 提供可搜索的字体目录和实时样张，可调整文本、字重、字号与行高，并检查所选字体的字形覆盖。字体信息页展示字族 URI、原始版本和来源声明。

使用 `global.json` 指定的 SDK，在仓库根目录启动桌面应用。

```sh
dotnet run --project gallery/FontsGallery.Desktop -f net10.0
```

## 文档

| 文档 | 内容 |
|---|---|
| [使用说明](docs/usage.md) | Avalonia 和 AtomUI 接入、字族 URI 与 Gallery 用法。 |
| [架构与工作原理](docs/architecture.md) | 包职责、内嵌资源解析与注册生命周期。 |
| [工程维护](docs/engineering.md) | 构建、测试、包校验和发布流程。 |
| [自定义字体库工程规范](docs/custom-font-library-engineering.md) | 新建字体库及新增字族时的组织和验证要求。 |

## 字体致谢

感谢以下字体提供方公开发布本项目收录的原始字体。

- **阿里巴巴（中国）有限公司** — Alibaba Sans、阿里巴巴普惠体 3.0。 [阿里巴巴字体](https://fonts.alibabagroup.com/)
- **The Inter Project Authors** — Inter。 [Inter 项目](https://rsms.me/inter/)
- **JetBrains s.r.o.** — JetBrains Mono。 [JetBrains Mono 项目](https://github.com/JetBrains/JetBrainsMono)

## 许可

封装代码采用仓库许可证中的 LGPL 3.0 条款。普惠体 3.0 随包附带原始法律声明，Inter 和 JetBrains Mono 随包附带各自的 SIL Open Font License 1.1。Alibaba Sans 的来源已记录，适用的原始许可仍待核实。 [代码许可证](LICENSE) · [普惠体法律声明](src/AtomUI.Fonts.AlibabaPuHuiTi/FONT-LICENSE.txt) · [Alibaba Sans 来源说明](src/AtomUI.Fonts.AlibabaSans/FONT-NOTICE.txt) · [Inter 许可证](src/AtomUI.Fonts.Inter/FONT-LICENSE.txt) · [JetBrains Mono 许可证](src/AtomUI.Fonts.JetBrainsMono/FONT-LICENSE.txt)
