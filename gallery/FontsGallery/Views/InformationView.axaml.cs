using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform;
using FontsGallery.ViewModels;

namespace FontsGallery.Views;

public partial class InformationView : GalleryReactiveUserControl<InformationViewModel>
{
    public InformationView() => AvaloniaXamlLoader.Load(this);

    private void OpenPreview(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { } model)
        {
            FontsGalleryModule.Navigate(model.HostScreen, "preview", model.SelectedFont);
        }
    }

    private void ShowNotice(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button button || ViewModel is not { } model)
        {
            return;
        }

        var resource = new Uri($"avares://FontsGallery/Assets/Notices/{model.SelectedFont.PackageId}.txt");
        if (!AssetLoader.Exists(resource))
        {
            return;
        }

        using var reader = new StreamReader(AssetLoader.Open(resource));
        var flyout = new Flyout
        {
            Content = new ScrollViewer
            {
                Width = 510,
                MaxHeight = 420,
                Padding = new Thickness(10),
                Content = new SelectableTextBlock { Text = reader.ReadToEnd(), TextWrapping = TextWrapping.Wrap }
            }
        };
        flyout.ShowAt(button);
    }
}
