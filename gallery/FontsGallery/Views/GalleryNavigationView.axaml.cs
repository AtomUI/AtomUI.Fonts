using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.Localization;
using AtomUI.Toolkits.GalleryBase.Navigation;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using FontsGallery.ViewModels;
using ReactiveUI;
using Button = AtomUI.Desktop.Controls.Button;

namespace FontsGallery.Views;

public partial class GalleryNavigationView : GalleryReactiveUserControl<GalleryNavigationViewModel>, IGallerySidebarNavMenuHost
{
    private readonly Button _collapseButton;
    private readonly PathIcon _collapseIcon;
    private readonly PathIcon _expandIcon;

    public NavMenu SidebarNavMenu => this.FindControl<NavMenu>("NavigationMenu")!;
    public Control SidebarHeaderAction => _collapseButton;

    public GalleryNavigationView()
    {
        AvaloniaXamlLoader.Load(this);
        _collapseIcon = FontsGalleryModule.CreateIcon(AntDesignIconKind.MenuFoldOutlined);
        _expandIcon = FontsGalleryModule.CreateIcon(AntDesignIconKind.MenuUnfoldOutlined);
        _collapseButton = new Button
        {
            Name = "NavigationCollapseButton",
            Width = 40,
            Height = 40,
            ButtonType = ButtonType.Text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        _collapseButton.Click += (_, _) => SidebarNavMenu.IsInlineCollapsed = !SidebarNavMenu.IsInlineCollapsed;

        var configuration = FontsGalleryModule.Configuration;
        foreach (var node in new GalleryNavigationMenuAdapter().BuildNodes(configuration.NavigationNodes))
        {
            SidebarNavMenu.Items.Add(node);
        }

        SidebarNavMenu.DefaultSelectedPath = new TreeNodePath(configuration.DefaultRoute.ToString()!);
        UpdateCollapseButton();

        this.WhenActivated(disposables =>
        {
            SidebarNavMenu.NavMenuItemClick += HandleNavigationClick;
            Disposable.Create(() => SidebarNavMenu.NavMenuItemClick -= HandleNavigationClick).DisposeWith(disposables);
            GalleryText.Instance.PropertyChanged += HandleLanguageChanged;
            Disposable.Create(() => GalleryText.Instance.PropertyChanged -= HandleLanguageChanged).DisposeWith(disposables);
            SidebarNavMenu.GetObservable(NavMenu.IsInlineCollapsedProperty).Subscribe(_ => UpdateCollapseButton()).DisposeWith(disposables);

            if (ViewModel is { } model)
            {
                model.HostScreen.Router.CurrentViewModel.Subscribe(route =>
                {
                    model.SelectedItem = SidebarNavMenu.Items.OfType<NavMenuNode>()
                        .FirstOrDefault(node => node.ItemKey?.ToString() == route?.UrlPathSegment);
                }).DisposeWith(disposables);
            }
        });
    }

    private void HandleNavigationClick(object? sender, NavMenuItemClickEventArgs args)
    {
        if (args.NavMenuItem.ItemKey is { } key && ViewModel?.CanNavigateTo(key) == true)
        {
            ViewModel.NavigateToCommand.Execute(key).Subscribe();
        }
    }

    private void HandleLanguageChanged(object? sender, PropertyChangedEventArgs e)
    {
        foreach (var (item, descriptor) in SidebarNavMenu.Items.OfType<NavMenuNode>().Zip(FontsGalleryModule.Configuration.NavigationNodes))
        {
            if (descriptor.Header is IGalleryLocalizedText label)
            {
                item.Header = label.Resolve();
            }
        }

        UpdateCollapseButton();
    }

    private void UpdateCollapseButton()
    {
        var collapsed = SidebarNavMenu.IsInlineCollapsed;
        _collapseButton.Icon = collapsed ? _expandIcon : _collapseIcon;
        AutomationProperties.SetName(_collapseButton,
            collapsed ? GalleryText.Instance.ExpandNavigation : GalleryText.Instance.CollapseNavigation);
    }
}
