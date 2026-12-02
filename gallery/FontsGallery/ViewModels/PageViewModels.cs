using FontsGallery.Models;
using ReactiveUI;

namespace FontsGallery.ViewModels;

public abstract class GalleryPageViewModel(IScreen screen, string route) : ReactiveObject, IRoutableViewModel
{
    public string UrlPathSegment => route;
    public IScreen HostScreen => screen;
    public GalleryText Text => GalleryText.Instance;
}

public sealed class OverviewViewModel(IScreen screen) : GalleryPageViewModel(screen, "overview")
{
    private FontDescriptor _installFont = FontCatalog.All[0];

    public IReadOnlyList<FontDescriptor> Featured { get; } = FontCatalog.All.Where(font => font.IsFeatured).Take(2).ToArray();

    public FontDescriptor InstallFont
    {
        get => _installFont;
        set
        {
            if (value is null || value == _installFont)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _installFont, value);
            this.RaisePropertyChanged(nameof(CliCommand));
            this.RaisePropertyChanged(nameof(PackageReference));
            this.RaisePropertyChanged(nameof(PackageManagerCommand));
            this.RaisePropertyChanged(nameof(RegistrationSnippet));
            this.RaisePropertyChanged(nameof(AxamlSnippet));
        }
    }

    public string CliCommand => $"dotnet add package {InstallFont.PackageId} --version {FontsGalleryModule.PackageVersion}";
    public string PackageReference => $"<PackageReference Include=\"{InstallFont.PackageId}\" Version=\"{FontsGalleryModule.PackageVersion}\" />";
    public string PackageManagerCommand => $"Install-Package {InstallFont.PackageId} -Version {FontsGalleryModule.PackageVersion}";
    public string RegistrationSnippet => $"using {InstallFont.PackageId};{Environment.NewLine}{Environment.NewLine}AppBuilder.Configure<App>(){Environment.NewLine}    .{InstallFont.RegisterMethod}()";
    public string AxamlSnippet => $"<TextBlock FontFamily=\"{InstallFont.FamilyUri}\" Text=\"Hello, Avalonia\" />";
}

public sealed class CommunityViewModel(IScreen screen) : GalleryPageViewModel(screen, "community");

public sealed class PreviewPageViewModel(IScreen screen) : GalleryPageViewModel(screen, "preview"), IDisposable
{
    public FontPreviewViewModel Preview { get; } = new();

    public void Dispose() => Preview.Dispose();
}

public sealed class InformationViewModel(IScreen screen) : GalleryPageViewModel(screen, "information")
{
    private FontDescriptor _selectedFont = FontCatalog.All[0];

    public FontDescriptor SelectedFont
    {
        get => _selectedFont;
        set
        {
            if (value is not null)
            {
                this.RaiseAndSetIfChanged(ref _selectedFont, value);
            }
        }
    }
}
