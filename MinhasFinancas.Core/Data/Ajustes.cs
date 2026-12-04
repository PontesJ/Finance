using System.Text.Json;

namespace MinhasFinancas.Data;

/// <summary>Ajustes deste celular: aparência.</summary>
public class Ajustes
{
    /// <summary>"sistema", "claro" ou "escuro".</summary>
    public string Tema { get; set; } = "sistema";

    /// <summary>Cor de destaque (ver <see cref="Cores"/>).</summary>
    public string Cor { get; set; } = "roxo";

    public Ajustes Clone() => (Ajustes)MemberwiseClone();
}

/// <summary>Cor de destaque: id, nome, cor no tema escuro, cor no tema claro.</summary>
public record CorDestaque(string Id, string Nome, string Escuro, string Claro);

public static class Cores
{
    public static readonly IReadOnlyList<CorDestaque> Todas =
    [
        new("roxo", "Roxo", "#7c8cff", "#4f5bd5"),
        new("azul", "Azul", "#4fa3ff", "#1d6fd1"),
        new("verde", "Verde", "#34d399", "#0f8a5f"),
        new("turquesa", "Turquesa", "#2dd4bf", "#0e7f74"),
        new("rosa", "Rosa", "#f472b6", "#c2306f"),
        new("laranja", "Laranja", "#fb923c", "#c25a10"),
        new("amarelo", "Amarelo", "#facc15", "#a16207")
    ];

    public static CorDestaque Por(string id) => Todas.FirstOrDefault(c => c.Id == id) ?? Todas[0];

    /// <summary>Cor de fundo da página em cada tema (a mesma do app.css), para a barra do Android.</summary>
    public const string FundoEscuro = "#14161c";
    public const string FundoClaro = "#f3f4f7";
}

/// <summary>Lê e grava o ajustes.json deste celular.</summary>
public class AjustesStore
{
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };
    private readonly string _path;
    private Ajustes _atual;

    public event Action? Alterado;

    public AjustesStore(string pasta)
    {
        _path = Path.Combine(pasta, "ajustes.json");
        _atual = Ler(pasta);
    }

    /// <summary>Lê sem precisar do serviço (usado ao abrir o app, para pintar o fundo no tema certo).</summary>
    public static Ajustes Ler(string pasta)
    {
        var path = Path.Combine(pasta, "ajustes.json");
        try
        {
            return File.Exists(path) ? JsonSerializer.Deserialize<Ajustes>(File.ReadAllText(path), JsonOpts) ?? new() : new();
        }
        catch (JsonException) { return new(); }   // arquivo estragado: volta ao padrão
    }

    /// <summary>Cópia dos ajustes atuais (alterar a cópia não muda nada até chamar <see cref="Salvar"/>).</summary>
    public Ajustes Atual => _atual.Clone();

    public void Salvar(Ajustes a)
    {
        _atual = a.Clone();
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var tmp = _path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(_atual, JsonOpts));
        File.Move(tmp, _path, overwrite: true);
        Alterado?.Invoke();
    }

    public void Alterar(Action<Ajustes> mudar)
    {
        var a = Atual;
        mudar(a);
        Salvar(a);
    }
}
