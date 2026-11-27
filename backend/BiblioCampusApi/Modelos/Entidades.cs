namespace BiblioCampusApi.Modelos;

/// <summary>Usuário (funcionário da biblioteca) que pode fazer login no sistema.</summary>
public class Usuario
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;

    /// <summary>Senha guardada como hash PBKDF2 (nunca em texto puro).</summary>
    public string SenhaHash { get; set; } = string.Empty;
}

/// <summary>Aluno (lado "1" do relacionamento 1:N com Empréstimo).</summary>
public class Aluno
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    /// <summary>Somente dígitos, único no sistema.</summary>
    public string Cpf { get; set; } = string.Empty;

    /// <summary>Registro acadêmico (8 dígitos), único no sistema.</summary>
    public string Ra { get; set; } = string.Empty;

    /// <summary>Validade da carteirinha da biblioteca.</summary>
    public DateTime ValidadeCarteirinha { get; set; }

    /// <summary>Adicionado na 2ª migration (evolução do modelo).</summary>
    public string? Email { get; set; }

    public List<Emprestimo> Emprestimos { get; set; } = new();
}

/// <summary>Livro do acervo (lado "1" do relacionamento 1:N com Empréstimo).</summary>
public class Livro
{
    public int Id { get; set; }

    /// <summary>ISBN-13 somente com dígitos, único no sistema.</summary>
    public string Isbn { get; set; } = string.Empty;

    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int QuantidadeExemplares { get; set; }

    public List<Emprestimo> Emprestimos { get; set; } = new();
}

/// <summary>Empréstimo (lado "N": pertence a um Aluno e a um Livro).</summary>
public class Emprestimo
{
    public int Id { get; set; }

    public DateTime DataEmprestimo { get; set; }
    public DateTime DataPrevistaDevolucao { get; set; }

    /// <summary>Nulo enquanto o livro não foi devolvido.</summary>
    public DateTime? DataDevolucao { get; set; }

    /// <summary>Adicionado na 2ª migration (evolução do modelo).</summary>
    public string? Observacao { get; set; }

    public int AlunoId { get; set; }
    public Aluno? Aluno { get; set; }

    public int LivroId { get; set; }
    public Livro? Livro { get; set; }
}
