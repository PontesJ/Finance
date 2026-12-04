using Microsoft.Maui.Platform;
using MinhasFinancas.Data;
using MinhasFinancas.Services;

namespace MinhasFinancas.Mobile.Services;

public class MauiPlataforma : IPlataforma
{
    /// <summary>A página do BlazorWebView (para pintar o fundo no tema).</summary>
    public ContentPage? Pagina { get; set; }

    public bool SistemaEscuro => Application.Current?.PlatformAppTheme == AppTheme.Dark;

    public event Action? SistemaTemaMudou;

    public void AvisarTemaSistema() => SistemaTemaMudou?.Invoke();

    public void AplicarTemaNativo(bool escuro) => MainThread.BeginInvokeOnMainThread(() =>
    {
        var cor = Color.FromArgb(escuro ? Cores.FundoEscuro : Cores.FundoClaro);
        if (Pagina is not null) Pagina.BackgroundColor = cor;
#if ANDROID
        // Ícones da barra de status/navegação: claros no tema escuro, escuros no tema claro.
        if (Microsoft.Maui.ApplicationModel.Platform.CurrentActivity?.Window is { } janela)
        {
            var controle = AndroidX.Core.View.WindowCompat.GetInsetsController(janela, janela.DecorView);
            controle.AppearanceLightStatusBars = !escuro;
            controle.AppearanceLightNavigationBars = !escuro;
            // Até o Android 14 a barra tem cor própria; do 15 em diante o app desenha por trás dela.
            if (!OperatingSystem.IsAndroidVersionAtLeast(35))
            {
#pragma warning disable CA1422, CS0618
                janela.SetStatusBarColor(cor.ToPlatform());
                janela.SetNavigationBarColor(cor.ToPlatform());
#pragma warning restore CA1422, CS0618
            }
        }
#endif
    });
}
