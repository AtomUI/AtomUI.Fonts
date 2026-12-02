# AtomUI.Fonts

面向 Avalonia 的内嵌字体包和桌面 Fonts Gallery。各字族可以独立安装，共享包提供字体注册功能。

| 字族包 | 字族 |
|---|---|
| `AtomUI.Fonts.AlibabaSans` | Alibaba Sans |
| `AtomUI.Fonts.AlibabaPuHuiTi` | Alibaba PuHuiTi 3.0 |

## 快速接入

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
<TextBlock FontFamily="fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0" Text="你好，Avalonia" />
```

AtomUI 应用接入和 Gallery 启动见[使用说明](docs/usage.md)。项目设计与维护见[架构与工作原理](docs/architecture.md)、
[工程维护](docs/engineering.md)和[自定义字体库工程规范](docs/custom-font-library-engineering.md)。 [English](README.md)

原始字体的来源、许可记录和实际字面见各字族清单。仓库的 [LICENSE](LICENSE) 适用于封装代码。 [Alibaba Sans 清单](src/AtomUI.Fonts.AlibabaSans/font-manifest.json) · [普惠体清单](src/AtomUI.Fonts.AlibabaPuHuiTi/font-manifest.json)
