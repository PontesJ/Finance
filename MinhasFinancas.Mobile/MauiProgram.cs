using MinhasFinancas.Data;
using MinhasFinancas.Mobile.Services;
using MinhasFinancas.Services;

namespace MinhasFinancas.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddMauiBlazorWebView();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        // Dados: arquivo JSON na pasta privada do app
        builder.Services.AddSingleton(_ => new FinanceStore(Path.Combine(FileSystem.AppDataDirectory, "lancamentos.json")));

        // Troca de arquivos (compartilhar / escolher)
        builder.Services.AddSingleton<IFileExchange, MauiFileExchange>();

        // Mês e filtros da tela inicial (mantidos ao navegar)
        builder.Services.AddSingleton<HomeState>();

        return builder.Build();
    }
}
