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
