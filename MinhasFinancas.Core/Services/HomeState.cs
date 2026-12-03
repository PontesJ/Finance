namespace MinhasFinancas.Services;

/// <summary>
/// Mês e filtros da tela inicial. Singleton: sobrevive à navegação (abrir um lançamento e voltar),
/// mas volta ao mês atual quando o app é fechado.
/// </summary>
public class HomeState
{
    public DateOnly Mes { get; set; } = PrimeiroDia(DateOnly.FromDateTime(DateTime.Today));

    /// <summary>"todos", "gastos" ou "ganhos".</summary>
    public string Filtro { get; set; } = "todos";

    /// <summary>Categoria selecionada no resumo ("" = todas).</summary>
    public string Categoria { get; set; } = "";

    /// <summary>Resumo por categoria aberto ou fechado.</summary>
    public bool CategoriasAbertas { get; set; } = true;

    /// <summary>A tela inicial deve voltar pro topo em vez de restaurar a rolagem.</summary>
    public bool ScrollToTop { get; set; }

    /// <summary>Avisa a tela inicial (se estiver aberta) que voltou para o mês atual.</summary>
    public event Action? Reset;

    public void IrPara(DateOnly data)
    {
        var mes = PrimeiroDia(data);
        if (mes != Mes) { Mes = mes; Categoria = ""; ScrollToTop = true; }
    }

    /// <summary>Volta pro mês atual e limpa os filtros.</summary>
    public void Clear()
    {
        Mes = PrimeiroDia(DateOnly.FromDateTime(DateTime.Today));
        Filtro = "todos";
        Categoria = "";
        ScrollToTop = true;
        Reset?.Invoke();
    }

    private static DateOnly PrimeiroDia(DateOnly d) => new(d.Year, d.Month, 1);
}
