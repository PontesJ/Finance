using Microsoft.AspNetCore.Components.WebView.Maui;
using MinhasFinancas.Data;
using MinhasFinancas.Mobile.Services;

namespace MinhasFinancas.Mobile;

/// <summary>Página única: um BlazorWebView com as telas da MinhasFinancas.Core.</summary>
public class MainPage : ContentPage
{
    public MainPage(MauiPlataforma plataforma)
    {
        // Já abre com o fundo do tema escolhido (sem piscar escuro quando o tema é claro).
        var aj = AjustesStore.Ler(FileSystem.AppDataDirectory);
        var escuro = global::MinhasFinancas.Services.Tema.Escuro(aj, plataforma.SistemaEscuro);
        BackgroundColor = Color.FromArgb(escuro ? Cores.FundoEscuro : Cores.FundoClaro);
        plataforma.Pagina = this;

        var webView = new BlazorWebView { HostPage = "wwwroot/index.html" };
        webView.RootComponents.Add(new RootComponent
        {
            Selector = "#app",
            ComponentType = typeof(MinhasFinancas.Components.Routes)
        });

        Content = webView;
    }
}
