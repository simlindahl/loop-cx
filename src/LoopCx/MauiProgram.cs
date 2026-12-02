using LoopCx.Features.StartRun;
using Microsoft.AspNetCore.Components.WebView.Maui;

namespace LoopCx;

internal static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();

        return builder.Build();
    }
}

internal sealed class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var view = new BlazorWebView
        {
            HostPage = "wwwroot/index.html",
            StartPath = LaunchWordmark.TakeStartPath()
        };
        view.BlazorWebViewInitialized += (_, args) =>
        {
            args.WebView.SetBackgroundColor(global::Android.Graphics.Color.Rgb(17, 17, 17));
        };
        view.HandlerChanged += (_, _) =>
        {
            if (view.Handler?.PlatformView is global::Android.Webkit.WebView webView)
            {
                var fontScale = webView.Context?.Resources?.Configuration?.FontScale ?? 1;
                webView.Settings.TextZoom = (int)Math.Round(fontScale * 100);

                if (Platform.CurrentActivity is MainActivity activity)
                {
                    activity.AppWebView = webView;
                }
            }
        };
        view.RootComponents.Add(new RootComponent
        {
            Selector = "#app",
            ComponentType = typeof(StartRunPage)
        });

        return new Window(new ContentPage
        {
            Content = view,
            SafeAreaEdges = new SafeAreaEdges(SafeAreaRegions.Container),
            BackgroundColor = Color.FromArgb("#111111")
        });
    }
}
