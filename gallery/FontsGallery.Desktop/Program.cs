using AtomUI;
using AtomUI.Fonts.AlibabaPuHuiTi;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;
using Avalonia;
using ReactiveUI.Avalonia;
namespace FontsGallery.Desktop;
public static class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<GalleryApplication>()
        .UseReactiveUI(builder => builder.ConfigureViewLocator(FontsGalleryModule.RegisterViews))
        .UseAtomUIPlatformDetect().WithAtomUIDefaultOptions()
        // Font packages register on the AppBuilder chain before the Gallery uses their collections.
        .WithFontAlibabaSans()
        .WithFontAlibabaPuHuiTi()
        .WithFontInter()
        .WithFontJetBrainsMono()
        .UseAtomUI(GalleryApplication.Configure).LogToTrace();
}
