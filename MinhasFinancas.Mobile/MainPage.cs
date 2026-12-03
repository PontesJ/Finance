using Microsoft.AspNetCore.Components.WebView.Maui;

namespace MinhasFinancas.Mobile;

/// <summary>Página única: um BlazorWebView com as telas da MinhasFinancas.Core.</summary>
public class MainPage : ContentPage
{
    public MainPage()
    {
        BackgroundColor = Color.FromArgb("#14161C");

        var webView = new BlazorWebView { HostPage = "wwwroot/index.html" };
        webView.RootComponents.Add(new RootComponent
        {
            Selector = "#app",
            ComponentType = typeof(MinhasFinancas.Components.Routes)
        });

        Content = webView;
    }
}
