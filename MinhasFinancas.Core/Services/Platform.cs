namespace MinhasFinancas.Services;

/// <summary>Arquivo escolhido no celular.</summary>
public record ArquivoEscolhido(string Nome, byte[] Conteudo);

/// <summary>Troca de arquivos com o celular (compartilhar / escolher arquivo).</summary>
public interface IFileExchange
{
    /// <summary>Abre o "Compartilhar" do Android com o arquivo (Drive, WhatsApp, Arquivos...).</summary>
    Task ShareTextFileAsync(string fileName, string content);

    /// <summary>Abre o seletor de arquivos e devolve o arquivo, ou null se cancelar.</summary>
    Task<ArquivoEscolhido?> PickFileAsync(string titulo);
}

/// <summary>Tema do celular (implementado no projeto Mobile).</summary>
public interface IPlataforma
{
    /// <summary>O Android está no modo escuro.</summary>
    bool SistemaEscuro { get; }

    /// <summary>O usuário trocou o modo claro/escuro do Android.</summary>
    event Action? SistemaTemaMudou;

    /// <summary>Pinta o fundo nativo e ajusta os ícones da barra de status para o tema.</summary>
    void AplicarTemaNativo(bool escuro);
}
