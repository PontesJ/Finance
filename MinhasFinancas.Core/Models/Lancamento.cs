using System.Globalization;

namespace MinhasFinancas.Models;

public enum TipoLancamento
{
    Gasto,
    Ganho
}

/// <summary>Um gasto ou um ganho (as linhas das tabelas "Gastos" e "Ganhos" da planilha).</summary>
public class Lancamento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public TipoLancamento Tipo { get; set; } = TipoLancamento.Gasto;
    public DateOnly Data { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    /// <summary>"O que" na planilha (ex.: Ifood, Uber, Salário).</summary>
    public string Descricao { get; set; } = "";
    public string Categoria { get; set; } = "";

    /// <summary>Sempre positivo; o sinal vem do Tipo.</summary>
    public decimal Valor { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.Now;
    public DateTime AtualizadoEm { get; set; } = DateTime.Now;

    /// <summary>Valor com sinal: gastos negativos, ganhos positivos.</summary>
    public decimal ValorComSinal => Tipo == TipoLancamento.Gasto ? -Valor : Valor;
}

public static class Fmt
{
    public static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public static readonly string[] Meses =
        ["Janeiro", "Fevereiro", "Março", "Abril", "Maio", "Junho",
         "Julho", "Agosto", "Setembro", "Outubro", "Novembro", "Dezembro"];

    private static readonly string[] DiasSemana = ["Dom", "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb"];

    /// <summary>R$ 1.234,56</summary>
    public static string Dinheiro(decimal v) => "R$ " + v.ToString("#,##0.00", PtBr);

    /// <summary>Dinheiro com sinal: "- R$ 10,00" / "+ R$ 10,00".</summary>
    public static string DinheiroSinal(decimal v) => (v < 0 ? "- " : "+ ") + Dinheiro(Math.Abs(v));

    /// <summary>"Dezembro 2026"</summary>
    public static string Mes(DateOnly d) => $"{Meses[d.Month - 1]} {d.Year}";

    /// <summary>"Ter, 01/12"</summary>
    public static string Dia(DateOnly d) => $"{DiasSemana[(int)d.DayOfWeek]}, {d:dd/MM}";

    public static string Label(this TipoLancamento t) => t == TipoLancamento.Gasto ? "Gasto" : "Ganho";
}
