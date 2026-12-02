using AtomUI;
using AtomUI.Localization;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace FontsGallery.Views;

public partial class FontsWindow : AtomUI.Desktop.Controls.Window
{
    private readonly GalleryWorkspaceViewModel _workspace;
    private readonly GalleryShellView _shell;
    private readonly ILanguageManager? _languageManager;

    public FontsWindow()
    {
        _workspace = new GalleryWorkspaceViewModel(FontsGalleryModule.Configuration);
        _languageManager = Application.Current?.GetLanguageManager();
        if (_languageManager is not null)
        {
            FontsGalleryModule.UpdateLanguage(_workspace, _languageManager.Current.CurrentLanguage == LanguageTags.ZhCN);
            _languageManager.LanguageChanged += HandleLanguageChanged;
        }

        DataContext = _workspace;
        AvaloniaXamlLoader.Load(this);
        ApplyLayoutDirection();
        _shell = new GalleryShellView(FontsGalleryModule.Configuration,
            new GalleryNavigationView { ViewModel = _workspace.Navigation }, _workspace.Router);
        this.FindControl<Grid>("ShellHost")!.Children.Add(_shell);
    }

    protected override void OnClosed(EventArgs e)
    {
        if (_languageManager is not null)
        {
            _languageManager.LanguageChanged -= HandleLanguageChanged;
        }

        FontsGalleryModule.ReleaseWorkspace(_workspace);
        _shell.Dispose();
        _workspace.Dispose();
        base.OnClosed(e);
    }

    private void HandleLanguageChanged(object? sender, LanguageChangedEventArgs e)
    {
        FontsGalleryModule.UpdateLanguage(_workspace, e.Result.NewState.CurrentLanguage == LanguageTags.ZhCN);
        ApplyLayoutDirection();
    }
}
