using FontsGallery.Models;
using ReactiveUI;

namespace FontsGallery.ViewModels;

public sealed class GalleryText : ReactiveObject
{
    public static GalleryText Instance { get; } = new();

    private bool _isChinese;

    private GalleryText()
    {
    }

    public bool IsChinese => _isChinese;

    internal void SetLanguage(bool chinese)
    {
        if (_isChinese != chinese)
        {
            _isChinese = chinese;
            this.RaisePropertyChanged(string.Empty);
        }
    }

    public string WritingSystem(FontWritingSystem script) => script == FontWritingSystem.Han
        ? Select("中文字族", "Han") : Select("拉丁字族", "Latin");
    public string FormatPage(int page, int pages) => Select($"第 {page} / {pages} 页", $"Page {page} of {pages}");
    public string FormatResults(int count, int total) => Select($"{count} / {total} 个字族", $"{count} of {total} families");

    public string Overview => Select("概览", "Overview");
    public string Community => Select("社区", "Community");
    public string Catalog => Select("字体目录", "Font catalog");
    public string Preview => Select("字体预览", "Font preview");
    public string Information => Select("字体信息", "Font information");
    public string ExpandNavigation => Select("展开导航", "Expand navigation");
    public string CollapseNavigation => Select("折叠导航", "Collapse navigation");
    public string OverviewDescription => Select("为 Avalonia 应用探索、试排和接入字体。", "Explore, test, and integrate font families for Avalonia applications.");
    public string BrowseCatalog => Select("浏览字体目录", "Explore fonts");
    public string Featured => Select("精选字族", "Featured families");
    public string ViewAll => Select("查看全部字体", "View all fonts");
    public string QuickStart => Select("快速接入", "Quick start");
    public string InstallDescription => Select("选择字族安装，在应用的 AppBuilder 链上注册。", "Install the family you need and register it on your AppBuilder chain.");
    public string PackageManager => Select("包管理器", "Package Manager");
    public string Copy => Select("复制", "Copy");
    public string RegisterAndUse => Select("注册与使用", "Register and use");
    public string LearningResources => Select("学习资源", "Learning resources");
    public string Manual => Select("AtomUI 使用手册", "AtomUI manual");
    public string ApiReference => Select("AtomUI API 参考", "AtomUI API reference");
    public string CatalogDescription => Select("按名称、别名、包 ID 或主要书写系统查找字族。", "Find a family by name, alias, package ID, or writing system.");
    public string Search => Select("搜索字体", "Search fonts");
    public string SearchPlaceholder => Select("输入字族名称或包 ID", "Search by family name or package ID");
    public string PrimaryWritingSystem => Select("主要书写系统", "Primary writing system");
    public string AllWritingSystems => Select("全部书写系统", "All writing systems");
    public string Sort => Select("排序", "Sort by");
    public string CatalogOrder => Select("目录顺序", "Catalog order");
    public string FamilyName => Select("字族名称", "Family name");
    public string OriginalWeights => Select("字重数量", "Most weights");
    public string FaceTable => Select("原始字面", "Original faces");
    public string ClearFilters => Select("清除筛选", "Clear filters");
    public string EmptySearch => Select("没有找到匹配的字族，可尝试其他关键词。", "No matching families. Try another search.");
    public string PreviousPage => Select("上一页", "Previous");
    public string NextPage => Select("下一页", "Next");
    public string Details => Select("详情", "Details");
    public string OpenPreview => Select("预览", "Preview");
    public string PreviewDescription => Select("输入自己的文字，查看原始字体的排印和覆盖情况。", "Set your own text in the original fonts and check glyph coverage.");
    public string Typesetting => Select("排版设置", "Typesetting");
    public string Specimen => Select("实时样张", "Specimen");
    public string Paragraph => Select("段落", "Paragraph");
    public string Characters => Select("字符", "Characters");
    public string Custom => Select("自定义", "Custom");
    public string TextEditor => Select("样张文本", "Sample text");
    public string ChooseFont => Select("输入字族名称进行筛选", "Type a family name to filter");
    public string Weight => Select("字重", "Weight");
    public string Face => Select("字面", "Font face");
    public string Size => Select("字号", "Font size");
    public string LineHeight => Select("行高", "Line height");
    public string Reset => Select("重置", "Reset");
    public string CoverageHelp => Select("覆盖按原始字体检查。缺字可能由系统字体补全。", "Coverage is checked against the original font. Missing glyphs may display through system fallback.");
    public string InformationDescription => Select("查阅 NuGet 包标识、原始字面、来源和许可。", "Check NuGet identity, original faces, and source notices.");
    public string FamilyUri => Select("字体 URI", "Family URI");
    public string SourceVersion => Select("原始字体版本", "Original font version");
    public string LicenseRecord => Select("许可记录", "License record");
    public string Recorded => Select("已收录原始声明", "Original notice recorded");
    public string Unverified => Select("原始许可待核实", "Original license unverified");
    public string OfficialSource => Select("官方来源", "Official source");
    public string PackagedNotice => Select("随包声明", "Packaged notice");
    public string Style => Select("样式", "Style");
    public string Examples => Select("样张", "Sample");
    public string CommunityDescription => Select("查阅项目资源、提交反馈并加入 AtomUI 社区。", "Find project resources, share feedback, and join the AtomUI community.");
    public string FontFeedback => Select("字体反馈", "Font feedback");
    public string About => Select("关于 AtomUI", "About AtomUI");
    public string Vision => Select("愿景", "Vision");
    public string VisionText => Select("致力于成为世界一流的生产力工具软件提供商。", "Build world-class productivity software.");
    public string Mission => Select("使命", "Mission");
    public string MissionText => Select("让数字世界建设者更高效。", "Help digital world builders work more efficiently.");
    public string Website => Select("官网", "Website");
    public string Incubation => Select("开源孵化支持", "Open-source incubation");
    public string IncubationDescription => Select("AtomUI OSS 纳入通明湖中心开源孵化体系，持续推进跨平台桌面软件与开发者生态建设。", "AtomUI OSS is part of the TLAIC open-source incubation program, supporting cross-platform desktop software and its developer ecosystem.");
    public string CommunityChannels => Select("社区渠道", "Community channels");
    public string QrHint => Select("点击放大二维码。", "Select a QR code to enlarge it.");
    public string WeChatOfficial => Select("微信公众号", "WeChat Official");
    public string WeChatGroup => Select("微信群", "WeChat Group");
    public string QQGroup => Select("QQ群", "QQ Group");

    public string Settings => Select("设置", "Settings");
    public string WindowOptions => Select("窗口选项", "Window Options");
    public string EnableFullScreen => Select("开启全屏", "Enable FullScreen");
    public string EnablePin => Select("开启窗口固定", "Enable Pin");
    public string EnableMinimize => Select("开启最小化", "Enable Minimize");
    public string EnableMaximize => Select("开启最大化", "Enable Maximize");
    public string EnableMove => Select("开启窗口移动", "Enable Move");
    public string EnableResize => Select("开启窗口设置大小", "Enable Resize");
    public string Theme => Select("主题", "Theme");
    public string Appearance => Select("外观模式", "Appearance");
    public string LightMode => Select("明亮模式", "Light Mode");
    public string DarkMode => Select("暗黑模式", "Dark Mode");
    public string FollowSystem => Select("跟随系统", "Follow System");
    public string CompactMode => Select("紧凑模式", "Compact Mode");
    public string EnableMotion => Select("开启动效", "Enable Motion");
    public string EnableInteractionFeedback => Select("开启交互反馈", "Enable interaction feedback");
    public string Language => Select("语言", "Language");
    public string LayoutDirection => Select("布局方向", "Layout direction");
    public string FollowLanguage => Select("跟随语言", "Follow language");
    public string LeftToRight => Select("从左到右（LTR）", "Left to right (LTR)");
    public string RightToLeft => Select("从右到左（RTL）", "Right to left (RTL)");

    private string Select(string chinese, string english) => _isChinese ? chinese : english;
}
