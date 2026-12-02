using System.Globalization;
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Localization;
using AtomUI.Toolkits.GalleryBase;
using Avalonia;
using Avalonia.Markup.Xaml;
using FontsGallery.Views;
namespace FontsGallery.Desktop;
public partial class GalleryApplication : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
    public static void Configure(IAtomUIBuilder builder)
    {
        builder.WithApplicationId("AtomUI.Fonts.Gallery");
        builder.UseLanguages(CultureInfo.CurrentUICulture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase) ? LanguageTags.ZhCN : LanguageTags.EnUS,
            [LanguageTags.EnUS, LanguageTags.ZhCN]);
        builder.UseDesktopControls();
        // Since 6.3 a design language has to be enabled explicitly; theme startup fails without one.
        builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
        builder.UseGalleryBase(FontsGalleryModule.Configure);
        builder.UseMainWindow(static _ => Task.FromResult<Avalonia.Controls.Window>(new FontsWindow()));
    }
}
