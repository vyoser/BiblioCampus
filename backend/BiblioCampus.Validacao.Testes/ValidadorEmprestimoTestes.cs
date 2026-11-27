using BiblioCampus.Validacao;

namespace BiblioCampus.Validacao.Testes;

public class ValidadorEmprestimoTestes
{
    private static readonly DateTime DataEmprestimo = new(2026, 11, 20);

    [Theory]
    [InlineData(0, true)]   // devolve no mesmo dia
    [InlineData(14, true)]  // prazo máximo
    [InlineData(15, false)] // passou do prazo máximo
    [InlineData(-1, false)] // antes do empréstimo
    public void ValidarPrazo_DeveAceitarAteQuatorzeDias(int diasDePrazo, bool esperado)
    {
        // Arrange
        var prevista = DataEmprestimo.AddDays(diasDePrazo);

        // Act
        var resultado = ValidadorEmprestimo.ValidarPrazo(DataEmprestimo, prevista);

        // Assert
        Assert.Equal(esperado, resultado.EhValido);
    }

    [Fact]
    public void ValidarDevolucao_AntesDoEmprestimo_DeveRetornarErro()
    {
        // Arrange
        var devolucao = DataEmprestimo.AddDays(-2);

        // Act
        var resultado = ValidadorEmprestimo.ValidarDevolucao(DataEmprestimo, devolucao);

        // Assert
        Assert.Contains("A data de devolução não pode ser antes da data do empréstimo.", resultado.Erros);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(2, true)]
    [InlineData(3, false)] // já está no limite
    public void ValidarLimiteDoAluno_DevePermitirAteTresEmAberto(int emAberto, bool esperado)
    {
        // Act
        var resultado = ValidadorEmprestimo.ValidarLimiteDoAluno(emAberto);

        // Assert
        Assert.Equal(esperado, resultado.EhValido);
    }

    [Fact]
    public void ValidarDisponibilidade_TodosExemplaresEmprestados_DeveRetornarErro()
    {
        // Arrange
        var exemplares = 2;
        var emprestados = 2;

        // Act
        var resultado = ValidadorEmprestimo.ValidarDisponibilidade(exemplares, emprestados);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Equal("Não há exemplares disponíveis deste livro no momento.", resultado.Erros[0]);
    }

    [Fact]
    public void ValidarDisponibilidade_ComExemplarLivre_DeveSerValido()
    {
        // Act
        var resultado = ValidadorEmprestimo.ValidarDisponibilidade(3, 2);

        // Assert
        Assert.True(resultado.EhValido);
    }

    [Fact]
    public void ValidarDatas_TudoVazio_DeveRetornarDoisErros()
    {
        // Act
        var resultado = ValidadorEmprestimo.ValidarDatas(null, null, null);

        // Assert
        Assert.Equal(2, resultado.Erros.Count);
    }
}
