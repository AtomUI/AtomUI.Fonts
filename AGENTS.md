# AtomUI.Fonts 工程约定

本仓库维护各字体独立 NuGet 包与统一 Fonts Gallery，不创建汇总字体包。字体包是 AtomUI 字体扩展，遵守 AtomUI 仓库的《AtomUI 字体扩展规范》（`docs/reference/typography/font-extension-specification.md`）。本仓库的文档只引用该规范，不复述规则；两者不一致时以规范为准。

- 默认在当前分支和目录工作。创建任何分支或 worktree 前，必须说明用途、来源分支、名称及路径，取得用户针对该方案明确回复「我同意」；其他研发授权均不能替代。
- 字族包和 `AtomUI.Fonts.Shared` 的依赖、公开 API 与注册边界以字体扩展规范为准。Gallery 与测试以普通应用消费者身份引用 AtomUI 框架包。
- 所有字族包统一使用 build/Version.props 中的 FontsVersion，共享包独立使用 FontsSharedVersion。AvaloniaVersion 是编译与验证所用的版本，作为依赖下界写入 nuspec。
- 字族包的公共约定集中在 build/FontPackage.props，由 src/Directory.Build.props 套用到 src/ 下的字族项目。新增字族时在 src/ 下建项目、放入 Assets 与三个公开类型、编写 font-manifest.json 与许可文件，并在 scripts/release/packages.json 登记。
- 幂等守卫位于 src/AtomUI.Fonts.Shared，字族项目通过 ProjectReference 使用它。打包后由 NuGet 解析共享程序集。
- 唯一的注册入口是各包的 `With<Family>Font(this AppBuilder)`。注册由应用负责，写在 AppBuilder 链上。
- 字体原始版本、资源校验值、实际变体和许可由各项目 font-manifest.json 记录。
- Gallery 只负责目录与预览状态，字体注册在 Desktop 宿主的 AppBuilder 链上完成。
- 工程内容直接说明本仓库的设计与规范。
- 输入、滚动、裁剪和命中问题先检查完整几何及覆盖层，保留原始触发条件和 UX 契约，使用单变量对照验证根因。
- 按规范为字族包和共享功能包执行各自适用的检查项。构建、测试及包验证结果必须来自实际执行。
- 截图及临时视觉验收代码放在仓库外或验收后清理。验收结论记录在对应任务的交付记录或候选包工件中。
- 完成开发后保留供用户审查，不自动提交、推送或发布。

参阅[架构与工作原理](docs/architecture.md)、[使用说明](docs/usage.md)、[工程维护](docs/engineering.md)和[自定义字体库工程规范](docs/custom-font-library-engineering.md)。
