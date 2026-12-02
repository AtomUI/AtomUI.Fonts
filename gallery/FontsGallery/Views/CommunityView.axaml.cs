using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using FontsGallery.ViewModels;

namespace FontsGallery.Views;

public partial class CommunityView : GalleryReactiveUserControl<CommunityViewModel>
{
    public CommunityView() => AvaloniaXamlLoader.Load(this);

    private void ShowQr(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: IImage image } button)
        {
            return;
        }

        var flyout = new Flyout
        {
            Content = new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(8),
                Child = new Image { Source = image, Width = 280, Height = 280, Stretch = Stretch.Uniform }
            }
        };
        flyout.ShowAt(button);
    }
}
