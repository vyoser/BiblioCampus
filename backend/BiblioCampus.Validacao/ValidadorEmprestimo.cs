namespace BiblioCampus.Validacao;

/// <summary>Regras de validação da entidade Empréstimo (novo na versão 1.1.0).</summary>
public static class ValidadorEmprestimo
{
    public const int PrazoMaximoDias = 14;
    public const int LimiteEmprestimosPorAluno = 3;

    /// <summary>
    /// Regra 9: data do empréstimo e data prevista de devolução obrigatórias;
    /// a devolução prevista fica entre o dia do empréstimo e no máximo 14 dias depois.
    /// </summary>
    public static ResultadoValidacao ValidarPrazo(DateTime? dataEmprestimo, DateTime? dataPrevista)
    {
        var resultado = new ResultadoValidacao();

        if (dataEmprestimo is null)
            resultado.AdicionarErro("A data do empréstimo é obrigatória.");

        if (dataPrevista is null)
            resultado.AdicionarErro("A data prevista de devolução é obrigatória.");

        if (dataEmprestimo is null || dataPrevista is null) return resultado;

        var dias = (dataPrevista.Value.Date - dataEmprestimo.Value.Date).Days;
        if (dias < 0)
            resultado.AdicionarErro("A devolução prevista não pode ser antes da data do empréstimo.");
        else if (dias > PrazoMaximoDias)
            resultado.AdicionarErro($"O prazo máximo de empréstimo é de {PrazoMaximoDias} dias.");

        return resultado;
    }

    /// <summary>Regra 10: a devolução (se houver) não pode ser antes do empréstimo.</summary>
    public static ResultadoValidacao ValidarDevolucao(DateTime? dataEmprestimo, DateTime? dataDevolucao)
    {
        var resultado = new ResultadoValidacao();

        if (dataEmprestimo is not null && dataDevolucao is not null && dataDevolucao.Value.Date < dataEmprestimo.Value.Date)
            resultado.AdicionarErro("A data de devolução não pode ser antes da data do empréstimo.");

        return resultado;
    }

    /// <summary>Regra 11: cada aluno pode ter no máximo 3 empréstimos em aberto ao mesmo tempo.</summary>
    public static ResultadoValidacao ValidarLimiteDoAluno(int emprestimosEmAberto)
    {
        var resultado = new ResultadoValidacao();

        if (emprestimosEmAberto >= LimiteEmprestimosPorAluno)
            resultado.AdicionarErro($"O aluno já tem {emprestimosEmAberto} empréstimo(s) em aberto. O limite é {LimiteEmprestimosPorAluno}.");

        return resultado;
    }

    /// <summary>Regra 12: só empresta se houver exemplar disponível (exemplares - emprestados &gt; 0).</summary>
    public static ResultadoValidacao ValidarDisponibilidade(int quantidadeExemplares, int exemplaresEmprestados)
    {
        var resultado = new ResultadoValidacao();

        if (exemplaresEmprestados >= quantidadeExemplares)
            resultado.AdicionarErro("Não há exemplares disponíveis deste livro no momento.");

        return resultado;
    }

    /// <summary>Executa as regras de datas do empréstimo de uma vez.</summary>
    public static ResultadoValidacao ValidarDatas(DateTime? dataEmprestimo, DateTime? dataPrevista, DateTime? dataDevolucao)
    {
        return new ResultadoValidacao()
            .Combinar(ValidarPrazo(dataEmprestimo, dataPrevista))
            .Combinar(ValidarDevolucao(dataEmprestimo, dataDevolucao));
    }
}
