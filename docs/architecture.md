# AtomUI.Fonts 架构与工作原理

AtomUI.Fonts 将原始字体封装为可单独安装的 Avalonia NuGet 包，并提供一个桌面 Gallery。公共契约以上游 AtomUI
仓库的《AtomUI 字体扩展规范》为准，规范路径为
`docs/reference/typography/font-extension-specification.md`。

## 项目与依赖

| 项目 | 职责 |
|---|---|
| `AtomUI.Fonts.<Family>` | 封装一个字族的原始文件、字体集合、常量和 AppBuilder 注册入口。现有字族包括 Alibaba Sans、Alibaba PuHuiTi 3.0、Inter 和 JetBrains Mono。 |
| `AtomUI.Fonts.Shared` | 维护跨字族使用的字体基础功能，目前提供幂等注册守卫。 |
| Fonts Gallery | 展示字族目录、样张、实际字面和包信息，以普通应用身份消费字体包。 |

字族项目直接引用 Avalonia 和共享功能项目。打包时，共享项目引用转为独立的 NuGet 依赖。共享包直接引用 Avalonia。
Gallery 和测试独立配置所需的框架依赖。 [共享功能项目](../src/AtomUI.Fonts.Shared/AtomUI.Fonts.Shared.csproj)

## 字体资产与解析

原始字体文件位于字族项目的 `Assets/` 下，通过 `AvaloniaResource` 嵌进各自的程序集。每个集合将一个
`fonts:` 键映射到该程序集的字体资源位置。以 `fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0` 为例，Avalonia 根据
`fonts:AlibabaPuHuiTi` 定位集合，再以片段中的内部字族名定位字族。选择字重时从该集合可用的字面中解析。
字族清单记录每个原始字面的版本、实际变体、来源和哈希。 [普惠体集合实现](../src/AtomUI.Fonts.AlibabaPuHuiTi/AlibabaPuHuiTiFontCollection.cs)

## 注册与生命周期

1. 应用在 AppBuilder 链上调用所选字族的 `With<Family>Font()`，将注册回调交给 `ConfigureFonts`。
2. Avalonia 在应用设置期间执行回调，并提供当前 `FontManager`。共享守卫以管理器实例为弱键，按字体集合 URI 区分注册记录。
3. 守卫在该管理器的锁内检查并添加集合，添加成功才记账。这使重复调用复用同一个集合，并允许另一管理器独立注册。
4. 样式和控件使用字族 URI 请求字体。应用的默认字体由宿主配置决定。

共享守卫仅跟踪经由自身入口完成的注册，其状态随管理器回收。 [注册入口](../src/AtomUI.Fonts.AlibabaPuHuiTi/AppBuilderExtension.cs) · [共享守卫](../src/AtomUI.Fonts.Shared/FontCollectionRegistration.cs)

## Gallery

Desktop 宿主在 AppBuilder 链上完成注册。目录、预览、字体信息和安装选择器读同一份字族数据。工作区持有预览和
目录状态，页面切换经 GalleryBase 导航完成。样张随字族、实际字重和排版参数更新。缺字检查读取当前原始字体的字形
映射，浏览到另一个字族时释放上一份检查集合。 [Desktop 启动入口](../gallery/FontsGallery.Desktop/Program.cs) · [字族目录](../gallery/FontsGallery/Models/FontCatalog.cs)

[应用使用说明](usage.md) · [工程维护](engineering.md)
