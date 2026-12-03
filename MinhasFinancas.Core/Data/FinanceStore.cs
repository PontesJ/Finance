using System.Text.Json;
using System.Text.Json.Serialization;
using MinhasFinancas.Models;

namespace MinhasFinancas.Data;

/// <summary>
/// Guarda tudo num arquivo JSON dentro da pasta privada do app.
/// Para uma pessoa só é mais que suficiente (milhares de lançamentos = algumas centenas de KB).
/// Backup: exportar/importar pela tela de configurações.
/// </summary>
public class FinanceStore
{
    private readonly string _path;
    private readonly Lock _lock = new();
    private List<Lancamento> _itens;

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public FinanceStore(string filePath)
    {
        _path = filePath;
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        _itens = File.Exists(_path)
            ? JsonSerializer.Deserialize<List<Lancamento>>(File.ReadAllText(_path), JsonOpts) ?? []
            : [];
    }

    public int Count { get { lock (_lock) return _itens.Count; } }

    /// <summary>Devolve cópias, pra tela poder editar sem mexer no estado até salvar.</summary>
    public List<Lancamento> GetAll()
    {
        lock (_lock) return _itens.Select(Clone).ToList();
    }

    public List<Lancamento> GetMes(int ano, int mes)
    {
        lock (_lock) return _itens.Where(x => x.Data.Year == ano && x.Data.Month == mes).Select(Clone).ToList();
    }

    public Lancamento? Get(Guid id)
    {
        lock (_lock)
        {
            var l = _itens.FirstOrDefault(x => x.Id == id);
            return l is null ? null : Clone(l);
        }
    }

    public void Save(Lancamento item)
    {
        lock (_lock)
        {
            item.AtualizadoEm = DateTime.Now;
            var idx = _itens.FindIndex(x => x.Id == item.Id);
            if (idx >= 0) _itens[idx] = Clone(item);
            else _itens.Add(Clone(item));
            Persist();
        }
    }

    public void Delete(Guid id)
    {
        lock (_lock)
        {
            _itens.RemoveAll(x => x.Id == id);
            Persist();
        }
    }

    // ---------- Sugestões para o formulário ----------

    /// <summary>Categorias já usadas nesse tipo, das mais usadas para as menos usadas.</summary>
    public List<string> Categorias(TipoLancamento tipo)
    {
        lock (_lock)
            return _itens.Where(x => x.Tipo == tipo && x.Categoria != "")
                .GroupBy(x => x.Categoria, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count()).Select(g => g.First().Categoria).ToList();
    }

    /// <summary>Descrições já usadas nesse tipo, das mais usadas para as menos usadas.</summary>
    public List<string> Descricoes(TipoLancamento tipo)
    {
        lock (_lock)
            return _itens.Where(x => x.Tipo == tipo && x.Descricao != "")
                .GroupBy(x => x.Descricao, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count()).Select(g => g.First().Descricao).ToList();
    }

    /// <summary>Categoria usada da última vez com essa descrição (ex.: "Uber" → "Transporte").</summary>
    public string? CategoriaDe(TipoLancamento tipo, string descricao)
    {
        lock (_lock)
            return _itens.Where(x => x.Tipo == tipo && string.Equals(x.Descricao, descricao.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.Data).ThenByDescending(x => x.AtualizadoEm)
                .Select(x => x.Categoria).FirstOrDefault();
    }

    // ---------- Importação da planilha ----------

    /// <summary>
    /// Adiciona só o que ainda não existe. Um lançamento "já existe" quando há outro com o mesmo
    /// tipo, data, descrição, categoria e valor. Lançamentos iguais repetidos no mesmo dia
    /// (ex.: duas corridas de Uber de mesmo valor) contam separado.
    /// </summary>
    /// <returns>Quantos foram adicionados.</returns>
    public int AddMissing(IEnumerable<Lancamento> novos)
    {
        lock (_lock)
        {
            var existentes = _itens.GroupBy(Chave).ToDictionary(g => g.Key, g => g.Count());
            var add = 0;
            foreach (var n in novos)
            {
                var k = Chave(n);
                if (existentes.TryGetValue(k, out var c) && c > 0) { existentes[k] = c - 1; continue; }
                _itens.Add(Clone(n));
                add++;
            }
            if (add > 0) Persist();
            return add;
        }
    }

    private static string Chave(Lancamento l) =>
        $"{l.Tipo}|{l.Data:yyyy-MM-dd}|{l.Descricao.Trim().ToUpperInvariant()}|{l.Categoria.Trim().ToUpperInvariant()}|{l.Valor:0.00}";

    // ---------- Backup ----------

    public string ExportJson()
    {
        lock (_lock) return JsonSerializer.Serialize(_itens.OrderBy(x => x.Data), JsonOpts);
    }

    /// <summary>Lê um backup sem aplicar. Lança exceção com mensagem amigável se o arquivo não servir.</summary>
    public static List<Lancamento> ParseBackup(string json)
    {
        List<Lancamento>? itens;
        try { itens = JsonSerializer.Deserialize<List<Lancamento>>(json, JsonOpts); }
        catch (JsonException) { throw new InvalidOperationException("Esse arquivo não é um backup válido do Minhas Finanças."); }
        if (itens is null || itens.Any(l => l.Id == Guid.Empty || l.Valor < 0))
            throw new InvalidOperationException("Esse arquivo não é um backup válido do Minhas Finanças.");
        return itens;
    }

    /// <summary>
    /// Substitui tudo. Antes guarda o estado atual em "lancamentos.antes-da-importacao.json"
    /// na mesma pasta, por segurança.
    /// </summary>
    public void ReplaceAll(List<Lancamento> itens)
    {
        lock (_lock)
        {
            if (File.Exists(_path))
                File.Copy(_path, Path.Combine(Path.GetDirectoryName(_path)!, "lancamentos.antes-da-importacao.json"), overwrite: true);
            _itens = itens.Select(Clone).ToList();
            Persist();
        }
    }

    private void Persist()
    {
        // Escreve num temporário e troca, pra não corromper o arquivo se cair no meio.
        var tmp = _path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(_itens, JsonOpts));
        File.Move(tmp, _path, overwrite: true);
    }

    private static Lancamento Clone(Lancamento l) =>
        JsonSerializer.Deserialize<Lancamento>(JsonSerializer.Serialize(l, JsonOpts), JsonOpts)!;
}
