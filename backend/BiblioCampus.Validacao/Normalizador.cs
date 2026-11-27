namespace BiblioCampus.Validacao;

/// <summary>
/// Funções de apoio para limpar textos antes de validar ou salvar
/// (ex.: "529.982.247-25" vira "52998224725"; "978-85-..." vira "97885...").
/// </summary>
public static class Normalizador
{
    /// <summary>Remove tudo que não for dígito. Nulo vira texto vazio.</summary>
    public static string SomenteDigitos(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
        return new string(texto.Where(char.IsDigit).ToArray());
    }
}
