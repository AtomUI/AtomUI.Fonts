using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FontsGallery.Models;
using FontsGallery.ViewModels;

namespace FontsGallery.Views;

public partial class OverviewView : GalleryReactiveUserControl<OverviewViewModel>
{
    public OverviewView() => AvaloniaXamlLoader.Load(this);

    private void BrowseCatalog(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { } model)
        {
            FontsGalleryModule.Navigate(model.HostScreen, "catalog");
        }
    }

    private void OpenFeaturedFont(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is { } model && sender is Button { Tag: FontDescriptor font })
        {
            FontsGalleryModule.Navigate(model.HostScreen, "preview", font);
        }
    }

    private async void CopyCommand(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string command } && TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
        {
            await clipboard.SetTextAsync(command);
        }
    }

    private void ToggleSnippets(object? sender, RoutedEventArgs e)
    {
        var snippets = this.FindControl<StackPanel>("RegistrationSnippets")!;
        snippets.IsVisible = !snippets.IsVisible;
        if (sender is Button button)
        {
            Avalonia.Automation.AutomationProperties.SetHelpText(button, snippets.IsVisible
                ? "Expanded"
                : "Collapsed");
        }
    }
}
