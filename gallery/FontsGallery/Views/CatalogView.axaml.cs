using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FontsGallery.Models;
using FontsGallery.ViewModels;

namespace FontsGallery.Views;

public partial class CatalogView : GalleryReactiveUserControl<FontCatalogViewModel>
{
    public CatalogView() => AvaloniaXamlLoader.Load(this);

    private void OpenPreview(object? sender, RoutedEventArgs e) => OpenFamily(sender, "preview");

    private void OpenInformation(object? sender, RoutedEventArgs e) => OpenFamily(sender, "information");

    private void OpenFamily(object? sender, string route)
    {
        if (ViewModel is { } model && sender is Button { Tag: FontDescriptor font })
        {
            FontsGalleryModule.Navigate(model.HostScreen, route, font);
        }
    }
}
