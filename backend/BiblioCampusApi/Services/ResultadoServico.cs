namespace BiblioCampusApi.Services;

public enum TipoResultado
{
    Sucesso,
    Invalido,      // vira 400 no Controller
    NaoEncontrado, // vira 404 no Controller
    NaoAutorizado  // vira 401 no Controller (login/senha errados)
}

/// <summary>
/// Resposta padrão dos Services. O Service decide SE deu certo;
/// o Controller só traduz o resultado para o código HTTP.
/// </summary>
public class ResultadoServico<T>
{
    public TipoResultado Tipo { get; private init; }
    public T? Dados { get; private init; }
    public IReadOnlyList<string> Erros { get; private init; } = Array.Empty<string>();

    public static ResultadoServico<T> Sucesso(T dados) =>
        new() { Tipo = TipoResultado.Sucesso, Dados = dados };

    public static ResultadoServico<T> Invalido(IEnumerable<string> erros) =>
        new() { Tipo = TipoResultado.Invalido, Erros = erros.ToList() };

    public static ResultadoServico<T> Invalido(string erro) => Invalido(new[] { erro });

    public static ResultadoServico<T> NaoEncontrado(string mensagem) =>
        new() { Tipo = TipoResultado.NaoEncontrado, Erros = new[] { mensagem } };

    public static ResultadoServico<T> NaoAutorizado(string mensagem) =>
        new() { Tipo = TipoResultado.NaoAutorizado, Erros = new[] { mensagem } };
}
