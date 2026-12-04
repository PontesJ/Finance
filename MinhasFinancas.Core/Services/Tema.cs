using Microsoft.JSInterop;
using MinhasFinancas.Data;

namespace MinhasFinancas.Services;

public static class Tema
{
    public static readonly (string Id, string Nome)[] Modos = [("sistema", "Sistema"), ("claro", "Claro"), ("escuro", "Escuro")];

    public static bool Escuro(Ajustes a, bool sistemaEscuro) => a.Tema switch
    {
        "claro" => false,
        "escuro" => true,
        _ => sistemaEscuro
    };

    /// <summary>Aplica no HTML (variáveis do app.css) e no Android (fundo e barra de status).</summary>
    public static async Task AplicarAsync(IJSRuntime js, IPlataforma plataforma, Ajustes a)
    {
        var escuro = Escuro(a, plataforma.SistemaEscuro);
        plataforma.AplicarTemaNativo(escuro);
        try { await js.InvokeVoidAsync("minhasFinancas.aplicarTema", escuro ? "escuro" : "claro", Cores.Por(a.Cor).Id); }
        catch (JSException) { }
        catch (InvalidOperationException) { }   // pré-renderização (sem JS ainda)
    }
}
