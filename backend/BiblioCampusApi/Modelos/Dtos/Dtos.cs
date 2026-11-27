namespace BiblioCampusApi.Modelos.Dtos;

// DTO = objeto que entra ou sai pela API. Separa o "formato da tela" do formato do banco.
// Campos de entrada são anuláveis (?) de propósito: assim, se o front não mandar um campo,
// quem responde é a biblioteca de validação, com a mensagem em português.

/// <summary>Formato padrão de erro devolvido pela API (400, 401, 404).</summary>
public record ErroRespostaDto(string Mensagem, IReadOnlyList<string> Erros);

// ---------- Autenticação ----------
public record LoginDto(string? Login, string? Senha);
public record TokenDto(string Token, DateTime ExpiraEm, string Nome);

// ---------- Aluno ----------
public record AlunoDto(string? Nome, string? Cpf, string? Ra, DateTime? ValidadeCarteirinha, string? Email);

public record AlunoRespostaDto(
    int Id, string Nome, string Cpf, string Ra, DateTime ValidadeCarteirinha, string? Email,
    int TotalEmprestimos, int EmprestimosEmAberto);

// ---------- Livro ----------
public record LivroDto(string? Isbn, string? Titulo, string? Autor, int? QuantidadeExemplares);

public record LivroRespostaDto(
    int Id, string Isbn, string Titulo, string Autor, int QuantidadeExemplares,
    int ExemplaresEmprestados, int ExemplaresDisponiveis);

// ---------- Empréstimo ----------
public record EmprestimoDto(
    int? AlunoId, int? LivroId,
    DateTime? DataEmprestimo, DateTime? DataPrevistaDevolucao, DateTime? DataDevolucao,
    string? Observacao);

public record EmprestimoRespostaDto(
    int Id, int AlunoId, string AlunoNome, string AlunoRa, int LivroId, string LivroTitulo,
    DateTime DataEmprestimo, DateTime DataPrevistaDevolucao, DateTime? DataDevolucao,
    string? Observacao, string Status, int DiasDeAtraso, decimal Multa);

// ---------- Relatório de devoluções ----------
public record LivroMaisEmprestadoDto(int LivroId, string Titulo, string Autor, int TotalEmprestimos);

public record AlunoAtrasoDto(int AlunoId, string Nome, string Ra, int TotalEmprestimos, int Atrasos, decimal Multa);

public record RelatorioDevolucoesDto(
    DateTime? Inicio, DateTime? Fim,
    int TotalEmprestimos, int Devolvidos, int DevolvidosNoPrazo, int DevolvidosComAtraso,
    int EmAberto, int EmAbertoAtrasados,
    decimal TaxaNoPrazoPercentual,
    decimal MultaPorDia, decimal MultaTotal,
    IReadOnlyList<LivroMaisEmprestadoDto> LivrosMaisEmprestados,
    IReadOnlyList<AlunoAtrasoDto> PorAluno);
