using BiblioCampus.Validacao;

namespace BiblioCampus.Validacao.Testes;

public class ValidadorLivroTestes
{
    [Theory]
    [InlineData("978-85-7522-001-6")] // com hífens
    [InlineData("9788535200027")]     // sem hífens
    [InlineData("978-65-0002-006-9")]
    public void ValidarIsbn_ComIsbnValido_DeveSerValido(string isbn)
    {
        // Act
        var resultado = ValidadorLivro.ValidarIsbn(isbn);

        // Assert
        Assert.True(resultado.EhValido);
    }

    [Theory]
    [InlineData("9788575220017")] // dígito verificador errado
    [InlineData("9771234567897")] // não começa com 978/979
    [InlineData("12345")]         // tamanho errado
    public void ValidarIsbn_ComIsbnInvalido_DeveRetornarErro(string isbn)
    {
        // Act
        var resultado = ValidadorLivro.ValidarIsbn(isbn);

        // Assert
        Assert.False(resultado.EhValido);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public void ValidarExemplares_ForaDoLimite_DeveSerInvalido(int quantidade)
    {
        // Act
        var resultado = ValidadorLivro.ValidarExemplares(quantidade);

        // Assert
        Assert.False(resultado.EhValido);
    }

    [Fact]
    public void ValidarExemplares_NoLimiteMaximo_DeveSerValido()
    {
        // Arrange
        var quantidade = ValidadorLivro.MaximoExemplares;

        // Act
        var resultado = ValidadorLivro.ValidarExemplares(quantidade);

        // Assert
        Assert.True(resultado.EhValido);
    }

    [Fact]
    public void Validar_SemAutor_DeveRetornarMensagemDoAutor()
    {
        // Act
        var resultado = ValidadorLivro.Validar("9788575220016", "Engenharia de Software", "", 3);

        // Assert
        Assert.Single(resultado.Erros);
        Assert.Equal("O autor é obrigatório (entre 3 e 100 caracteres).", resultado.Erros[0]);
    }
}
