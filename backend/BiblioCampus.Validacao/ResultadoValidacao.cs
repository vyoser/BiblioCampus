namespace BiblioCampus.Validacao;

/// <summary>
/// Resultado de uma validação: guarda a lista de mensagens de erro.
/// Se a lista estiver vazia, os dados são válidos.
/// </summary>
public class ResultadoValidacao
{
    private readonly List<string> _erros = new();

    /// <summary>Mensagens de erro encontradas (somente leitura).</summary>
    public IReadOnlyList<string> Erros => _erros;

    /// <summary>Verdadeiro quando nenhuma regra foi violada.</summary>
    public bool EhValido => _erros.Count == 0;

    public void AdicionarErro(string mensagem) => _erros.Add(mensagem);

    /// <summary>Junta os erros de outro resultado neste.</summary>
    public ResultadoValidacao Combinar(ResultadoValidacao outro)
    {
        _erros.AddRange(outro.Erros);
        return this;
    }
}
