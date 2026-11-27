using BiblioCampus.Validacao;

namespace BiblioCampus.Validacao.Testes;

public class ValidadorAlunoTestes
{
    private static readonly DateTime Hoje = new(2026, 11, 27);

    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("11144477735")]
    [InlineData("935.411.347-80")]
    public void ValidarCpf_ComCpfValido_DeveSerValido(string cpf)
    {
        // Arrange (o CPF vem do InlineData)

        // Act
        var resultado = ValidadorAluno.ValidarCpf(cpf);

        // Assert
        Assert.True(resultado.EhValido);
    }

    [Theory]
    [InlineData("529.982.247-24")] // dígito verificador errado
    [InlineData("111.111.111-11")] // todos iguais
    [InlineData("123")]            // tamanho errado
    public void ValidarCpf_ComCpfInvalido_DeveRetornarErro(string cpf)
    {
        // Act
        var resultado = ValidadorAluno.ValidarCpf(cpf);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains("CPF inválido.", resultado.Erros);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidarNome_Vazio_DeveRetornarErroDeObrigatorio(string? nome)
    {
        // Act
        var resultado = ValidadorAluno.ValidarNome(nome);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains("O nome do aluno é obrigatório.", resultado.Erros);
    }

    [Theory]
    [InlineData("20261234", true)]
    [InlineData("2026123", false)]   // 7 dígitos
    [InlineData("202612345", false)] // 9 dígitos
    [InlineData("2026-1234", false)] // com traço
    public void ValidarRa_DeveExigirOitoNumeros(string ra, bool esperado)
    {
        // Act
        var resultado = ValidadorAluno.ValidarRa(ra);

        // Assert
        Assert.Equal(esperado, resultado.EhValido);
    }

    [Fact]
    public void ValidarValidadeCarteirinha_Vencida_DeveRetornarErro()
    {
        // Arrange
        var ontem = Hoje.AddDays(-1);

        // Act
        var resultado = ValidadorAluno.ValidarValidadeCarteirinha(ontem, Hoje);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.StartsWith("Carteirinha vencida", resultado.Erros[0]);
    }

    [Fact]
    public void ValidarValidadeCarteirinha_VencendoHoje_AindaEhValida()
    {
        // Act
        var resultado = ValidadorAluno.ValidarValidadeCarteirinha(Hoje, Hoje);

        // Assert
        Assert.True(resultado.EhValido);
    }

    [Theory]
    [InlineData(null, true)]                     // opcional
    [InlineData("ana.souza@aluno.edu.br", true)]
    [InlineData("ana.souza", false)]             // sem @
    [InlineData("ana@souza", false)]             // sem domínio
    public void ValidarEmail_DeveAceitarVazioOuFormatoValido(string? email, bool esperado)
    {
        // Act
        var resultado = ValidadorAluno.ValidarEmail(email);

        // Assert
        Assert.Equal(esperado, resultado.EhValido);
    }

    [Fact]
    public void Validar_ComTodosOsCamposErrados_DeveAcumularErros()
    {
        // Arrange
        var validadeVencida = Hoje.AddYears(-1);

        // Act
        var resultado = ValidadorAluno.Validar("", "000", "1", validadeVencida, Hoje, "x@");

        // Assert
        Assert.Equal(5, resultado.Erros.Count);
    }

    [Fact]
    public void Validar_ComAlunoCorreto_DeveSerValido()
    {
        // Act
        var resultado = ValidadorAluno.Validar(
            "Ana Souza", "529.982.247-25", "20261234", Hoje.AddMonths(6), Hoje, "ana.souza@aluno.edu.br");

        // Assert
        Assert.True(resultado.EhValido);
        Assert.Empty(resultado.Erros);
    }
}
