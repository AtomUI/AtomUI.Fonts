# AtomUI.Fonts 工程维护

本页说明当前仓库的构建、验证和发布入口。跨字族工程实施见[自定义字体库工程规范](custom-font-library-engineering.md)，
公共契约见上游 AtomUI 仓库的《AtomUI 字体扩展规范》。

## 配置来源

| 内容 | 维护入口 |
|---|---|
| SDK | [global.json](../global.json) |
| 字族包版本、共享包版本、Avalonia 编译和依赖下界 | [Version.props](../build/Version.props) |
| Debug 与 Release 目标框架 | [Common.props](../build/Common.props) |
| `src/` 项目的共用打包配置 | 根目录的 [Directory.Build.props](../Directory.Build.props) 按项目路径导入 [FontPackage.props](../build/FontPackage.props) |
| 外部包依赖 | [Directory.Packages.props](../Directory.Packages.props) |
| 包路径、源码清单、共享依赖和代表字符 | [发布清单](../scripts/release/packages.json) |

所有字族包统一使用 `FontsVersion`，共享包独立使用 `FontsSharedVersion`。实际字体的原始版本、字面和许可来自各自的
`font-manifest.json` 与随包声明。Debug 使用开发目标框架，Release 覆盖 `Common.props` 中的全部发布框架。

## 本地构建与验证

从仓库根目录执行。Release 构建后复用同一份产物运行测试。

```sh
python3 scripts/release/validate_nupkg.py --sources-only
python3 -m unittest discover -s scripts/release/tests -v
dotnet build AtomUI.Fonts.slnx -c Release
dotnet test AtomUI.Fonts.slnx -c Release --no-build --no-restore
```

源码校验检查清单、字体实际元数据、哈希及随包文档。字体契约测试检查真实 Skia 解析、注册生命周期、公开 API 和
程序集依赖，Gallery 测试覆盖预览状态与目录。需要视觉验收时，将结论记录在对应任务的交付记录，媒体和临时驱动放在
仓库外。 [字体契约测试](../tests/AtomUI.Fonts.Tests/FontContractTests.cs) · [Gallery 测试](../tests/FontsGallery.Tests/PreviewTests.cs) · [跨平台 CI](../.github/workflows/ci.yml)

## 新增或更新字族

依[自定义字体库工程规范](custom-font-library-engineering.md)录入字体资产。新增字族时加入解决方案，更新发布清单，
为真实字体探针登记代表字符，并接入适用的契约测试和 Gallery 目录。Gallery 的字族注册由其 Desktop 宿主完成。
[解决方案](../AtomUI.Fonts.slnx) · [字体目录](../gallery/FontsGallery/Models/FontCatalog.cs) · [Desktop 启动入口](../gallery/FontsGallery.Desktop/Program.cs)

## 候选包检查

Release 构建完成后，在本次验证专用的输出目录对选中项目各打包一次。以下示例验证共享包与普惠体组合，运行前将
`host_rid` 设为当前宿主的运行时标识符，例如 `osx-arm64`。

```sh
mkdir -p .artifacts/Nuget
candidate_dir="$(mktemp -d .artifacts/Nuget/candidate.XXXXXX)"
package_ids='AtomUI.Fonts.Shared,AtomUI.Fonts.AlibabaPuHuiTi'
font_version="$(dotnet msbuild src/AtomUI.Fonts.AlibabaPuHuiTi/AtomUI.Fonts.AlibabaPuHuiTi.csproj -getProperty:FontsVersion -nologo)"

dotnet pack src/AtomUI.Fonts.Shared/AtomUI.Fonts.Shared.csproj -c Release --no-build --no-restore -o "$candidate_dir"
dotnet pack src/AtomUI.Fonts.AlibabaPuHuiTi/AtomUI.Fonts.AlibabaPuHuiTi.csproj -c Release --no-build --no-restore -o "$candidate_dir"

python3 scripts/release/validate_nupkg.py "$candidate_dir" \
  --expected-version "$font_version" --packages "$package_ids" --write-checksums
python3 scripts/release/verify_candidate_consumption.py "$candidate_dir" \
  --packages "$package_ids" --rid "$host_rid"
```

包校验按版本、布局、目标框架、依赖和原始字节检查候选包。消费探针从候选目录恢复 NuGet，并在实际产物上验证
普通发布和 NativeAOT 下的字体解析。对应包、`SHA256SUMS` 和 `consumer-verification.json` 一起作为验收证据。
包校验通过 `--expected-version` 核对所有字族包的版本。消费探针从 `Version.props` 读取两个版本，包校验也从该文件读取共享包版本。 [包校验工具](../scripts/release/validate_nupkg.py) · [消费探针](../scripts/release/verify_candidate_consumption.py)

## 正式发布

发布由手动 [Font package release 工作流](../.github/workflows/release-fonts.yml) 执行。填写经过评审的完整
`SourceRef`，可用 `Packages` 缩小范围。 `PublishToNuget` 默认为 `false`，用于构建和校验候选包。正式候选通过
`--expected-commit` 核对来源。发布解析器逐包检查公共源版本、发布版本门槛和 Shared 依赖。GitHub Actions 摘要列出所选包的目标版本、公共源版本和受阻原因。
所选包中有任意一个受阻时，本批次会在上传前停止，可通过 `Packages` 单独选择已符合条件的包。字体许可由发布维护者确认。
[发布解析器](../scripts/release/resolve_release_version.py)

阿里巴巴两个字族包的独立首发使用 `6.3.2`。维护者批准了该版本的兼容性例外，发布清单记录了适用的包和版本。
从 `6.3.1` 升级需要迁移注册调用并重新编译。 [发布清单](../scripts/release/packages.json) · [Alibaba Sans 迁移](../src/AtomUI.Fonts.AlibabaSans/README.nuget.md#upgrading-from-631) · [Alibaba PuHuiTi 迁移](../src/AtomUI.Fonts.AlibabaPuHuiTi/README.nuget.md#upgrading-from-631)

发布阶段复核构建阶段保存的同一份候选包、校验和及消费证据。同批包含共享包时，工作流先上传共享包。字族包上传前，
工作流以一小时为等待上限，确认所需共享版本已进入公共源索引且包文件可下载。等待超时后可以等共享包就绪，再用 `Packages`
选择剩余字族重新运行。上传结果逐包记录，上传失败或结果不明时停止本批次的后续上传。

上传使用 NuGet 可信发布。NuGet 策略绑定 `AtomUI/AtomUI.Fonts` 仓库的 `release-fonts.yml` 和
`production` 环境，包所有者为 `chinware`。GitHub 的 `production` 环境接受 `release/6.0` 分支。
策略使用 `AtomUI.Fonts.*` 覆盖本仓字族包和共享包。只有发布作业可请求 GitHub OIDC。共享包和字族包分别在各自上传前换取短期凭据。
[NuGet 可信发布](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)
