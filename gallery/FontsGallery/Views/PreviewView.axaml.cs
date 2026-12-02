using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FontsGallery.ViewModels;

namespace FontsGallery.Views;

public partial class PreviewView : GalleryReactiveUserControl<PreviewPageViewModel>
{
    public PreviewView() => AvaloniaXamlLoader.Load(this);

    private void OpenInformation(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { } model)
        {
            FontsGalleryModule.Navigate(model.HostScreen, "information", model.Preview.SelectedFont);
        }
    }

    private void ResetPreview(object? sender, RoutedEventArgs e) => ViewModel?.Preview.Reset();
}
