# AtomUI.Fonts 使用说明

## 选择并安装字族

在应用项目中安装需要的字族包。NuGet 会按所安装版本的包元数据解析依赖。

```sh
dotnet add package AtomUI.Fonts.AlibabaSans
```

需要普惠体时使用以下命令。

```sh
dotnet add package AtomUI.Fonts.AlibabaPuHuiTi
```

| 字族包 | 注册方法 | 字族 URI |
|---|---|---|
| `AtomUI.Fonts.AlibabaSans` | `WithAlibabaSansFont()` | `fonts:AlibabaSans#Alibaba Sans` |
| `AtomUI.Fonts.AlibabaPuHuiTi` | `WithAlibabaPuHuiTiFont()` | `fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0` |
| `AtomUI.Fonts.Inter` | `WithAtomUIInterFont()` | `fonts:AtomUIInter#Inter` |
| `AtomUI.Fonts.JetBrainsMono` | `WithJetBrainsMonoFont()` | `fonts:JetBrainsMono#JetBrains Mono` |

实际收录的字面、原始版本和许可来源见字族清单。 [Alibaba Sans 字体清单](../src/AtomUI.Fonts.AlibabaSans/font-manifest.json) · [Alibaba PuHuiTi 字体清单](../src/AtomUI.Fonts.AlibabaPuHuiTi/font-manifest.json) · [Inter 字体清单](../src/AtomUI.Fonts.Inter/font-manifest.json) · [JetBrains Mono 字体清单](../src/AtomUI.Fonts.JetBrainsMono/font-manifest.json)

从 `AtomUI.Fonts.Inter` 6.x 升级时，将 `IAtomUIBuilder` 上的 `UseAtomUIInterFont()` 移到 `AppBuilder` 链，
在 `UseAtomUI` 前调用 `WithAtomUIInterFont()`。原有的字族 URI 可继续使用。 [Inter 包说明](../src/AtomUI.Fonts.Inter/README.nuget.md)

从 `AtomUI.Fonts.JetBrainsMono` 6.x 升级时，在 `AppBuilder` 链上调用 `WithJetBrainsMonoFont()`，放在 `UseAtomUI` 前，
并移除原 `IAtomUIBuilder` 回调中的 `UseJetBrainsMonoFont()`。原有的字族 URI 可继续使用。 [JetBrains Mono 包说明](../src/AtomUI.Fonts.JetBrainsMono/README.nuget.md)

## 在 Avalonia 应用中注册

下面以已配置桌面生命周期的 Avalonia 应用为例。

```csharp
using AtomUI.Fonts.AlibabaPuHuiTi;
using Avalonia;

AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .WithAlibabaPuHuiTiFont()
    .StartWithClassicDesktopLifetime(args);
```

同时使用多个字族时，在同一条 AppBuilder 链上调用各自的扩展方法，并引入相应包的命名空间。

## 在 AtomUI 应用中注册

在已有 AppBuilder 链上把字族注册添加到 `UseAtomUI` 之前。下面的 `ConfigureAtomUI` 代表宿主原有的配置回调。

```csharp
using AtomUI;
using AtomUI.Fonts.AlibabaPuHuiTi;
using Avalonia;

AppBuilder.Configure<App>()
    .UseAtomUIPlatformDetect()
    .WithAtomUIDefaultOptions()
    .WithAlibabaPuHuiTiFont()
    .UseAtomUI(ConfigureAtomUI)
    .StartWithClassicDesktopLifetime(args);
```

[Fonts Gallery 的实际启动入口](../gallery/FontsGallery.Desktop/Program.cs)

## 在界面上使用

注册后，在控件上用完整字族 URI 选用字体。需要指定应用默认字体时，在宿主已有的字体配置中填写同一个 URI。

```xml
<TextBlock FontFamily="fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0"
           FontWeight="Normal"
           Text="你好，Avalonia" />
```

## 运行 Fonts Gallery

在仓库根目录执行以下命令。用字体目录查找字族，进入预览调整文字、字号和字面，在字体信息中查看字族 URI、
原始版本和随包声明。预览的缺字提示以原始字体为准，屏幕渲染可能使用系统回退字体。

```sh
dotnet run --project gallery/FontsGallery.Desktop -f net10.0
```

Gallery 默认引用源码项目。验证 NuGet 消费时，配置候选包所在的 NuGet 源，并用
`-p:UsePublishedFonts=true` 切换到包引用。

[架构与工作原理](architecture.md) · [工程维护](engineering.md)
