using System.Globalization;
using System.IO.Compression;
using System.Xml.Linq;
using MinhasFinancas.Models;

namespace MinhasFinancas.Data;

/// <summary>Resultado da leitura da planilha, antes de aplicar.</summary>
public record PlanilhaLida(List<Lancamento> Itens, List<string> Abas, int LinhasIgnoradas)
{
    public int Gastos => Itens.Count(x => x.Tipo == TipoLancamento.Gasto);
    public int Ganhos => Itens.Count(x => x.Tipo == TipoLancamento.Ganho);
}

/// <summary>
/// Lê a planilha "Gastos" (.xlsx, exportada do Google Sheets ou do Excel), uma aba por mês:
///   Gastos: B = Data, C = O que, D = Categoria, E = Valor
///   Ganhos: G = Data, H = O que, I = Categoria, J = Valor
/// Os dados começam na linha 5. Linhas sem data ou sem valor numérico (cabeçalhos, anotações,
/// fórmulas soltas) são ignoradas. Lê o XML do .xlsx direto, sem biblioteca externa.
/// </summary>
public static class PlanilhaImporter
{
    private static readonly XNamespace S = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace R = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace Pr = "http://schemas.openxmlformats.org/package/2006/relationships";

    private const int PrimeiraLinha = 5;

    public static PlanilhaLida Ler(Stream xlsx)
    {
        ZipArchive zip;
        try { zip = new ZipArchive(xlsx, ZipArchiveMode.Read); }
        catch (InvalidDataException) { throw new InvalidOperationException("Esse arquivo não é uma planilha .xlsx."); }

        using (zip)
        {
            var workbook = LerXml(zip, "xl/workbook.xml")
                ?? throw new InvalidOperationException("Esse arquivo não é uma planilha .xlsx.");
            var rels = LerXml(zip, "xl/_rels/workbook.xml.rels");
            var shared = LerSharedStrings(zip);

            var alvos = rels?.Root?.Elements(Pr + "Relationship")
                .ToDictionary(e => (string)e.Attribute("Id")!, e => (string)e.Attribute("Target")!) ?? [];

            var itens = new List<Lancamento>();
            var abas = new List<string>();
            var ignoradas = 0;

            foreach (var sheet in workbook.Root!.Element(S + "sheets")?.Elements(S + "sheet") ?? [])
            {
                var nome = (string?)sheet.Attribute("name") ?? "";
                var rid = (string?)sheet.Attribute(R + "id");
                if (rid is null || !alvos.TryGetValue(rid, out var alvo)) continue;
                var caminho = alvo.StartsWith('/') ? alvo.TrimStart('/') : "xl/" + alvo;
                var doc = LerXml(zip, caminho);
                if (doc is null) continue;

                var celulas = LerCelulas(doc, shared);
                var antes = itens.Count;
                foreach (var linha in celulas.Keys.Select(k => k.Linha).Distinct().Where(l => l >= PrimeiraLinha).Order())
                {
                    ignoradas += LerLinha(celulas, linha, "B", "C", "D", "E", TipoLancamento.Gasto, itens);
                    ignoradas += LerLinha(celulas, linha, "G", "H", "I", "J", TipoLancamento.Ganho, itens);
                }
                if (itens.Count > antes) abas.Add(nome);
            }

            return new PlanilhaLida(itens, abas, ignoradas);
        }
    }

    /// <returns>1 se a linha tinha algo nessas colunas mas não deu pra ler, senão 0.</returns>
    private static int LerLinha(Dictionary<(string Col, int Linha), string> c, int linha,
        string colData, string colDesc, string colCat, string colValor, TipoLancamento tipo, List<Lancamento> destino)
    {
        c.TryGetValue((colData, linha), out var data);
        c.TryGetValue((colDesc, linha), out var desc);
        c.TryGetValue((colCat, linha), out var cat);
        c.TryGetValue((colValor, linha), out var valor);
        if (string.IsNullOrWhiteSpace(data) && string.IsNullOrWhiteSpace(desc) && string.IsNullOrWhiteSpace(valor)) return 0;

        if (!TryData(data, out var d) || !decimal.TryParse(valor, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) || v <= 0)
            return 1;

        destino.Add(new Lancamento
        {
            Tipo = tipo,
            Data = d,
            Descricao = (desc ?? "").Trim(),
            Categoria = string.IsNullOrWhiteSpace(cat) ? "Outros" : cat.Trim(),
            Valor = Math.Round(v, 2)
        });
        return 0;
    }

    /// <summary>Datas vêm como número serial do Excel (dias desde 30/12/1899) ou, às vezes, em ISO.</summary>
    private static bool TryData(string? s, out DateOnly d)
    {
        d = default;
        if (string.IsNullOrWhiteSpace(s)) return false;
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var serial))
        {
            if (serial < 30000 || serial > 80000) return false;   // ~1982 a ~2119: fora disso não é data
            d = DateOnly.FromDateTime(DateTime.FromOADate(serial));
            return true;
        }
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
        {
            d = DateOnly.FromDateTime(dt);
            return true;
        }
        return false;
    }

    private static Dictionary<(string Col, int Linha), string> LerCelulas(XDocument sheet, List<string> shared)
    {
        var res = new Dictionary<(string, int), string>();
        foreach (var c in sheet.Descendants(S + "c"))
        {
            var refe = (string?)c.Attribute("r");
            if (refe is null) continue;
            var col = new string(refe.TakeWhile(char.IsLetter).ToArray());
            if (!int.TryParse(refe[col.Length..], out var linha)) continue;

            var t = (string?)c.Attribute("t");
            var v = (string?)c.Element(S + "v");
            string? texto = t switch
            {
                "s" => int.TryParse(v, out var i) && i < shared.Count ? shared[i] : null,
                "inlineStr" => string.Concat(c.Descendants(S + "t").Select(x => x.Value)),
                _ => v
            };
            if (texto is not null) res[(col, linha)] = texto;
        }
        return res;
    }

    private static List<string> LerSharedStrings(ZipArchive zip)
    {
        var doc = LerXml(zip, "xl/sharedStrings.xml");
        if (doc is null) return [];
        return doc.Root!.Elements(S + "si")
            .Select(si => string.Concat(si.Descendants(S + "t").Select(t => t.Value)))
            .ToList();
    }

    private static XDocument? LerXml(ZipArchive zip, string caminho)
    {
        var entry = zip.GetEntry(caminho);
        if (entry is null) return null;
        using var s = entry.Open();
        return XDocument.Load(s);
    }
}
