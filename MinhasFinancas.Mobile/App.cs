using MinhasFinancas.Mobile.Services;

namespace MinhasFinancas.Mobile;

public class App : Application
{
    private readonly MauiPlataforma _plataforma;

    public App(MauiPlataforma plataforma)
    {
        _plataforma = plataforma;
        // Trocou claro/escuro no Android: o tema "Sistema" acompanha.
        RequestedThemeChanged += (_, _) => _plataforma.AvisarTemaSistema();
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new MainPage(_plataforma)) { Title = "Minhas Finanças" };
}
