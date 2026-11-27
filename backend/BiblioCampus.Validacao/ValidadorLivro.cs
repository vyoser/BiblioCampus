namespace BiblioCampus.Validacao;

/// <summary>Regras de validação da entidade Livro.</summary>
public static class ValidadorLivro
{
    public const int MaximoExemplares = 100;

    /// <summary>
    /// Regra 5: ISBN-13 válido (13 dígitos, começa com 978 ou 979 e dígito verificador correto).
    /// Aceita com ou sem hífens ("978-85-..." ou "97885...").
    /// </summary>
    public static ResultadoValidacao ValidarIsbn(string? isbn)
    {
        var resultado = new ResultadoValidacao();
        var digitos = Normalizador.SomenteDigitos(isbn);

        if (digitos.Length == 0)
            resultado.AdicionarErro("O ISBN é obrigatório.");
        else if (!IsbnEhValido(digitos))
            resultado.AdicionarErro("ISBN inválido. Informe o ISBN-13 (começa com 978 ou 979).");

        return resultado;
    }

    /// <summary>Regra 6: título (2 a 150 caracteres) e autor (3 a 100 caracteres) obrigatórios.</summary>
    public static ResultadoValidacao ValidarTituloEAutor(string? titulo, string? autor)
    {
        var resultado = new ResultadoValidacao();
        var textoTitulo = titulo?.Trim() ?? string.Empty;
        var textoAutor = autor?.Trim() ?? string.Empty;

        if (textoTitulo.Length < 2 || textoTitulo.Length > 150)
            resultado.AdicionarErro("O título é obrigatório (entre 2 e 150 caracteres).");

        if (textoAutor.Length < 3 || textoAutor.Length > 100)
            resultado.AdicionarErro("O autor é obrigatório (entre 3 e 100 caracteres).");

        return resultado;
    }

    /// <summary>Regra 7: quantidade de exemplares entre 1 e 100.</summary>
    public static ResultadoValidacao ValidarExemplares(int? quantidade)
    {
        var resultado = new ResultadoValidacao();

        if (quantidade is null)
            resultado.AdicionarErro("A quantidade de exemplares é obrigatória.");
        else if (quantidade < 1 || quantidade > MaximoExemplares)
            resultado.AdicionarErro("A quantidade de exemplares deve ser de 1 a 100.");

        return resultado;
    }

    /// <summary>Executa todas as regras do livro de uma vez.</summary>
    public static ResultadoValidacao Validar(string? isbn, string? titulo, string? autor, int? quantidadeExemplares)
    {
        return new ResultadoValidacao()
            .Combinar(ValidarIsbn(isbn))
            .Combinar(ValidarTituloEAutor(titulo, autor))
            .Combinar(ValidarExemplares(quantidadeExemplares));
    }

    // ISBN-13: pesos alternados 1 e 3; a soma de tudo (com o dígito verificador) tem que ser múltiplo de 10.
    private static bool IsbnEhValido(string digitos)
    {
        if (digitos.Length != 13) return false;
        if (!digitos.StartsWith("978") && !digitos.StartsWith("979")) return false;

        var soma = 0;
        for (var i = 0; i < 13; i++)
            soma += (digitos[i] - '0') * (i % 2 == 0 ? 1 : 3);

        return soma % 10 == 0;
    }
}
