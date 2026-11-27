using System.Text.RegularExpressions;

namespace BiblioCampus.Validacao;

/// <summary>Regras de validação da entidade Aluno.</summary>
public static class ValidadorAluno
{
    private static readonly Regex PadraoEmail = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    /// <summary>Regra 1: nome obrigatório, entre 3 e 100 caracteres.</summary>
    public static ResultadoValidacao ValidarNome(string? nome)
    {
        var resultado = new ResultadoValidacao();
        var texto = nome?.Trim() ?? string.Empty;

        if (texto.Length == 0)
            resultado.AdicionarErro("O nome do aluno é obrigatório.");
        else if (texto.Length < 3 || texto.Length > 100)
            resultado.AdicionarErro("O nome do aluno deve ter entre 3 e 100 caracteres.");

        return resultado;
    }

    /// <summary>
    /// Regra 2: CPF com 11 dígitos e dígitos verificadores corretos.
    /// Aceita com ou sem pontuação ("529.982.247-25" ou "52998224725").
    /// </summary>
    public static ResultadoValidacao ValidarCpf(string? cpf)
    {
        var resultado = new ResultadoValidacao();
        var digitos = Normalizador.SomenteDigitos(cpf);

        if (digitos.Length == 0)
        {
            resultado.AdicionarErro("O CPF é obrigatório.");
            return resultado;
        }

        if (!CpfEhValido(digitos))
            resultado.AdicionarErro("CPF inválido.");

        return resultado;
    }

    /// <summary>Regra 3: RA (registro acadêmico) com exatamente 8 dígitos.</summary>
    public static ResultadoValidacao ValidarRa(string? ra)
    {
        var resultado = new ResultadoValidacao();
        var digitos = Normalizador.SomenteDigitos(ra);

        if (digitos.Length == 0)
            resultado.AdicionarErro("O RA é obrigatório.");
        else if (digitos.Length != 8 || digitos.Length != ra!.Trim().Length)
            resultado.AdicionarErro("O RA deve ter exatamente 8 números.");

        return resultado;
    }

    /// <summary>
    /// Regra 4: a carteirinha da biblioteca não pode estar vencida na data de referência
    /// (data do cadastro ou data do empréstimo).
    /// A data de referência é parâmetro para que o teste não dependa do dia de hoje.
    /// </summary>
    public static ResultadoValidacao ValidarValidadeCarteirinha(DateTime? validade, DateTime dataReferencia)
    {
        var resultado = new ResultadoValidacao();

        if (validade is null)
            resultado.AdicionarErro("A validade da carteirinha é obrigatória.");
        else if (validade.Value.Date < dataReferencia.Date)
            resultado.AdicionarErro($"Carteirinha vencida em {validade.Value:dd/MM/yyyy}.");

        return resultado;
    }

    /// <summary>Executa as regras do aluno (versão 1.0.0, sem e-mail).</summary>
    public static ResultadoValidacao Validar(string? nome, string? cpf, string? ra, DateTime? validadeCarteirinha, DateTime dataReferencia)
    {
        return new ResultadoValidacao()
            .Combinar(ValidarNome(nome))
            .Combinar(ValidarCpf(cpf))
            .Combinar(ValidarRa(ra))
            .Combinar(ValidarValidadeCarteirinha(validadeCarteirinha, dataReferencia));
    }

    /// <summary>
    /// Regra 8 (novo na 1.1.0): e-mail é opcional, mas se for informado
    /// precisa ter formato válido (nome@dominio.algo) e até 100 caracteres.
    /// </summary>
    public static ResultadoValidacao ValidarEmail(string? email)
    {
        var resultado = new ResultadoValidacao();
        if (string.IsNullOrWhiteSpace(email)) return resultado;

        var texto = email.Trim();
        if (texto.Length > 100 || !PadraoEmail.IsMatch(texto))
            resultado.AdicionarErro("E-mail inválido. Use o formato nome@dominio.com.");

        return resultado;
    }

    /// <summary>
    /// Sobrecarga nova na 1.1.0 que inclui o e-mail.
    /// A versão antiga (sem e-mail) continua existindo, por isso a mudança é MINOR e não MAJOR.
    /// </summary>
    public static ResultadoValidacao Validar(string? nome, string? cpf, string? ra, DateTime? validadeCarteirinha, DateTime dataReferencia, string? email)
    {
        return Validar(nome, cpf, ra, validadeCarteirinha, dataReferencia)
            .Combinar(ValidarEmail(email));
    }

    private static bool CpfEhValido(string digitos)
    {
        if (digitos.Length != 11) return false;

        // CPFs com todos os dígitos iguais (111.111.111-11) passam na conta, mas não existem.
        if (digitos.Distinct().Count() == 1) return false;

        var numeros = digitos.Select(c => c - '0').ToArray();

        var primeiro = CalcularDigito(numeros, 9);
        if (numeros[9] != primeiro) return false;

        var segundo = CalcularDigito(numeros, 10);
        return numeros[10] == segundo;
    }

    // Soma ponderada dos "quantidade" primeiros dígitos (pesos decrescentes a partir de quantidade + 1).
    private static int CalcularDigito(int[] numeros, int quantidade)
    {
        var soma = 0;
        for (var i = 0; i < quantidade; i++)
            soma += numeros[i] * (quantidade + 1 - i);

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
