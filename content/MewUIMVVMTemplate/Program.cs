using Aprillz.MewUI;
using Aprillz.MewUI.Controls;
using MewUIMVVMTemplate.Services;
using MewUIMVVMTemplate.ViewModels;
using MewUIMVVMTemplate.Views;

// CS0122 for previous hotreload...removed

namespace MewUIMVVMTemplate;

class Program
{
    // Icon & Title change here
    public static IconSource Icon { get; set; } = IconSource.FromResource<MainView>("app.ico");
    public static string Title { get; set; } = "MewUI MVVM Template";

    [STAThread]
    static void Main()
    {
        Build();
    }

    static void Build()
    {
        // Register platforms and render backends;
        PlatformHandler.RegisterPlatform();
        BuildWindow();
    }

    static void BuildWindow()
    {
        var view = new MainView(new MainVM());
        // Use new Window() to create a normal window
        // NOTE: While using NativeCustomWindow
        // DO NOT ADD PADDING directly to `window` or the button will glitch
        var window = new NativeCustomWindow()
            .Content(view)
            .Resizable(480, 480)
            .Icon(Icon)
            .Title(Title)
            .OnLoaded(() => { })
            .OnClosed(() => { });

        Application.Run(window);
    }
}
