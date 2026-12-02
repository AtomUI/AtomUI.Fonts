using AtomUI.Desktop.Controls;
using AtomUI.Localization;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia.Interactivity;
using Avalonia.Media;
using FontsGallery.ViewModels;

namespace FontsGallery.Views;

public partial class FontsWindow
{
    public GalleryWorkspaceViewModel Workspace => _workspace;
    public GalleryText MenuText => GalleryText.Instance;

    private FlowDirection? _layoutDirectionOverride;

    protected override WindowTitleBar? NotifyCreateTitleBar(WindowTitleBar? oldTitleBar) =>
        new GalleryWindowTitleBar { Name = "PART_TitleBar" };

    protected override void NotifyConfigureTitleBar(WindowTitleBar titleBar)
    {
        base.NotifyConfigureTitleBar(titleBar);
        if (titleBar is GalleryWindowTitleBar gallery &&
            Resources.TryGetValue("GalleryMenu", out var resource) && resource is Menu menu)
        {
            menu.DataContext = this;
            gallery.Menu = menu;
        }
    }

    private void HandleTitleBarOption(object? sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem { Tag: WindowMenuOption option } item)
        {
            return;
        }

        switch (option)
        {
            case WindowMenuOption.Compact:
                Workspace.ToggleCompactModeCommand.Execute(item.IsChecked).Subscribe();
                break;
            case WindowMenuOption.Motion:
                if (!item.IsChecked)
                {
                    SetSiblingChecked(item, WindowMenuOption.InteractionFeedback, false);
                }

                Workspace.ToggleMotionCommand.Execute(item.IsChecked).Subscribe();
                break;
            case WindowMenuOption.InteractionFeedback:
                if (item.IsChecked)
                {
                    SetSiblingChecked(item, WindowMenuOption.Motion, true);
                }

                Workspace.ToggleWaveSpiritCommand.Execute(item.IsChecked).Subscribe();
                break;
            case WindowMenuOption.FollowLanguage:
                _layoutDirectionOverride = null;
                ApplyLayoutDirection();
                break;
            case WindowMenuOption.LeftToRight:
                _layoutDirectionOverride = FlowDirection.LeftToRight;
                ApplyLayoutDirection();
                break;
            case WindowMenuOption.RightToLeft:
                _layoutDirectionOverride = FlowDirection.RightToLeft;
                ApplyLayoutDirection();
                break;
        }
    }

    private static void SetSiblingChecked(MenuItem item, WindowMenuOption option, bool isChecked)
    {
        if (item.Parent is MenuItem parent &&
            parent.Items.OfType<MenuItem>().FirstOrDefault(sibling => sibling.Tag is WindowMenuOption kind && kind == option) is { } sibling)
        {
            sibling.IsChecked = isChecked;
        }
    }

    private void ApplyLayoutDirection()
    {
        var languageDirection = _languageManager?.Current.TextDirection == LanguageTextDirection.RightToLeft
            ? FlowDirection.RightToLeft
            : FlowDirection.LeftToRight;
        SetCurrentValue(FlowDirectionProperty, _layoutDirectionOverride ?? languageDirection);
    }
}

internal enum WindowMenuOption
{
    Compact,
    Motion,
    InteractionFeedback,
    FollowLanguage,
    LeftToRight,
    RightToLeft
}
