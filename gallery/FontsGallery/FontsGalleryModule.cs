using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using AtomUI.Icons.AntDesign;
using AtomUI.Toolkits.GalleryBase.Configuration;
using AtomUI.Toolkits.GalleryBase.Localization;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia.Controls;
using FontsGallery.Models;
using FontsGallery.ViewModels;
using FontsGallery.Views;
using ReactiveUI;

namespace FontsGallery;

public static class FontsGalleryModule
{
    private static readonly ConditionalWeakTable<IScreen, WorkspacePages> Pages = new();
    private static readonly GalleryBaseOptions ViewOptions = CreateOptions();

    public static string PackageVersion => typeof(FontsGalleryModule).Assembly.GetName().Version!.ToString(3);
    public static GalleryBaseConfiguration Configuration => GalleryBaseConfigurationProvider.GetRequired();

    public static void Configure(GalleryBaseOptions options)
    {
        options.Branding.AppName = "AtomUI Fonts";
        options.Branding.Logo = "avares://FontsGallery/Assets/atomui-fonts.svg";
        options.Branding.VersionText = PackageVersion;
        options.Branding.Links.Add(new GalleryLink("Website", "https://www.atomui.net", Icon(AntDesignIconKind.GlobalOutlined)));
        options.Branding.Links.Add(new GalleryLink("Gitee", "https://gitee.com/chinware/AtomUI", Icon(AntDesignIconKind.GiteeOutlined)));
        options.Branding.Links.Add(new GalleryLink("GitHub", "https://github.com/AtomUI/AtomUI.Fonts", Icon(AntDesignIconKind.GithubOutlined)));
        options.Shell.SidebarWidth = 264;
        options.Shell.InitialDesktopWindowSize = new(1280, 860);
        options.Shell.MinDesktopWindowSize = new(1040, 720);
        options.Navigation.DefaultRoute = "overview";
        options.Navigation
            .AddPage("overview", new MenuLabel(text => text.Overview), Icon(AntDesignIconKind.HomeOutlined))
            .AddPage("community", new MenuLabel(text => text.Community), Icon(AntDesignIconKind.TeamOutlined))
            .AddPage("catalog", new MenuLabel(text => text.Catalog), Icon(AntDesignIconKind.AppstoreOutlined))
            .AddPage("preview", new MenuLabel(text => text.Preview), Icon(AntDesignIconKind.FontSizeOutlined))
            .AddPage("information", new MenuLabel(text => text.Information), Icon(AntDesignIconKind.FileTextOutlined));

        options.Routes.Map<OverviewViewModel, OverviewView>("overview", screen => For(screen).Overview.Value);
        options.Routes.Map<CommunityViewModel, CommunityView>("community", screen => new(screen));
        options.Routes.Map<FontCatalogViewModel, CatalogView>("catalog", screen => For(screen).Catalog.Value);
        options.Routes.Map<PreviewPageViewModel, PreviewView>("preview", screen => For(screen).Preview.Value, static () => new());
        options.Routes.Map<InformationViewModel, InformationView>("information", screen => For(screen).Information.Value);
    }

    public static void RegisterViews(DefaultViewLocator locator) => ViewOptions.Routes.RegisterViews(locator);

    internal static void Navigate(IScreen screen, string route, FontDescriptor? font = null)
    {
        if (screen is not GalleryWorkspaceViewModel workspace)
        {
            throw new ArgumentException("Navigation requires a Gallery workspace.", nameof(screen));
        }

        if (font is not null)
        {
            if (route == "preview")
            {
                For(workspace).Preview.Value.Preview.SelectedFont = font;
            }
            else if (route == "information")
            {
                For(workspace).Information.Value.SelectedFont = font;
            }
        }

        // Keep the shell's current route synchronized with both sidebar and page actions.
        workspace.Navigation.NavigateToCommand.Execute(route).Subscribe();
    }

    internal static void UpdateLanguage(IScreen screen, bool chinese)
    {
        GalleryText.Instance.SetLanguage(chinese);
        if (!Pages.TryGetValue(screen, out var pages))
        {
            return;
        }

        if (pages.Catalog.IsValueCreated)
        {
            pages.Catalog.Value.ReloadLanguage();
        }

        if (pages.Preview.IsValueCreated)
        {
            pages.Preview.Value.Preview.ReloadLanguage();
        }
    }

    internal static void ReleaseWorkspace(IScreen screen)
    {
        if (Pages.TryGetValue(screen, out var pages) && pages.Preview.IsValueCreated)
        {
            pages.Preview.Value.Dispose();
        }

        Pages.Remove(screen);
    }

    internal static PathIcon CreateIcon(AntDesignIconKind kind) =>
        (PathIcon)new AntDesignIconProvider(kind).ProvideValue(null!);

    private static Func<PathIcon> Icon(AntDesignIconKind kind) => () => CreateIcon(kind);

    private static WorkspacePages For(IScreen screen) => Pages.GetValue(screen, static host => new(host));

    private static GalleryBaseOptions CreateOptions()
    {
        var options = new GalleryBaseOptions();
        Configure(options);
        return options;
    }

    private sealed class WorkspacePages(IScreen screen)
    {
        public Lazy<OverviewViewModel> Overview { get; } = new(() => new(screen));
        public Lazy<FontCatalogViewModel> Catalog { get; } = new(() => new(screen));
        public Lazy<PreviewPageViewModel> Preview { get; } = new(() => new(screen));
        public Lazy<InformationViewModel> Information { get; } = new(() => new(screen));
    }

    private sealed class MenuLabel(Func<GalleryText, string> text) : IGalleryLocalizedText
    {
        public object Resolve() => text(GalleryText.Instance);
    }
}
