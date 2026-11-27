using Microsoft.EntityFrameworkCore;
using BiblioCampus.Validacao;
using BiblioCampusApi.Dados;
using BiblioCampusApi.Modelos;
using BiblioCampusApi.Modelos.Dtos;

namespace BiblioCampusApi.Services;

public interface IEmprestimoService
{
    Task<List<EmprestimoRespostaDto>> ListarAsync();
    Task<ResultadoServico<EmprestimoRespostaDto>> ObterAsync(int id);
    Task<ResultadoServico<EmprestimoRespostaDto>> CriarAsync(EmprestimoDto dto);
    Task<ResultadoServico<EmprestimoRespostaDto>> AtualizarAsync(int id, EmprestimoDto dto);
    Task<ResultadoServico<EmprestimoRespostaDto>> DevolverAsync(int id);
    Task<ResultadoServico<bool>> ExcluirAsync(int id);
}

public class EmprestimoService : IEmprestimoService
{
    /// <summary>Regra de negócio: multa de R$ 1,00 por dia de atraso.</summary>
    public const decimal MultaPorDia = 1.00m;

    private readonly AppDbContext _db;

    public EmprestimoService(AppDbContext db) => _db = db;

    public async Task<List<EmprestimoRespostaDto>> ListarAsync()
    {
        var emprestimos = await ConsultaCompleta()
            .OrderByDescending(e => e.DataEmprestimo)
            .ToListAsync();

        return emprestimos.Select(ParaResposta).ToList();
    }

    public async Task<ResultadoServico<EmprestimoRespostaDto>> ObterAsync(int id)
    {
        var emprestimo = await ConsultaCompleta().FirstOrDefaultAsync(e => e.Id == id);

        return emprestimo is null
            ? ResultadoServico<EmprestimoRespostaDto>.NaoEncontrado($"Empréstimo {id} não encontrado.")
            : ResultadoServico<EmprestimoRespostaDto>.Sucesso(ParaResposta(emprestimo));
    }

    public async Task<ResultadoServico<EmprestimoRespostaDto>> CriarAsync(EmprestimoDto dto)
    {
        var erros = await ValidarAsync(dto, atual: null);
        if (erros.Count > 0) return ResultadoServico<EmprestimoRespostaDto>.Invalido(erros);

        var emprestimo = new Emprestimo();
        Preencher(emprestimo, dto);

        _db.Emprestimos.Add(emprestimo);
        await _db.SaveChangesAsync();

        return await ObterAsync(emprestimo.Id);
    }

    public async Task<ResultadoServico<EmprestimoRespostaDto>> AtualizarAsync(int id, EmprestimoDto dto)
    {
        var emprestimo = await _db.Emprestimos.FindAsync(id);
        if (emprestimo is null)
            return ResultadoServico<EmprestimoRespostaDto>.NaoEncontrado($"Empréstimo {id} não encontrado.");

        var erros = await ValidarAsync(dto, atual: emprestimo);
        if (erros.Count > 0) return ResultadoServico<EmprestimoRespostaDto>.Invalido(erros);

        Preencher(emprestimo, dto);
        await _db.SaveChangesAsync();

        return await ObterAsync(id);
    }

    /// <summary>Atalho para registrar a devolução com a data de hoje.</summary>
    public async Task<ResultadoServico<EmprestimoRespostaDto>> DevolverAsync(int id)
    {
        var emprestimo = await _db.Emprestimos.FindAsync(id);
        if (emprestimo is null)
            return ResultadoServico<EmprestimoRespostaDto>.NaoEncontrado($"Empréstimo {id} não encontrado.");

        if (emprestimo.DataDevolucao is not null)
            return ResultadoServico<EmprestimoRespostaDto>.Invalido(
                $"Este livro já foi devolvido em {emprestimo.DataDevolucao:dd/MM/yyyy}.");

        emprestimo.DataDevolucao = DateTime.Today;
        await _db.SaveChangesAsync();

        return await ObterAsync(id);
    }

    public async Task<ResultadoServico<bool>> ExcluirAsync(int id)
    {
        var emprestimo = await _db.Emprestimos.FindAsync(id);
        if (emprestimo is null)
            return ResultadoServico<bool>.NaoEncontrado($"Empréstimo {id} não encontrado.");

        _db.Emprestimos.Remove(emprestimo);
        await _db.SaveChangesAsync();
        return ResultadoServico<bool>.Sucesso(true);
    }

    /// <summary>Dias de atraso: conta até a devolução ou, se ainda está com o aluno, até hoje.</summary>
    public static int CalcularDiasDeAtraso(Emprestimo e)
    {
        var referencia = e.DataDevolucao?.Date ?? DateTime.Today;
        var dias = (referencia - e.DataPrevistaDevolucao.Date).Days;
        return Math.Max(dias, 0);
    }

    /// <summary>Regra de negócio: status calculado a partir das datas (não é digitado pelo usuário).</summary>
    public static string CalcularStatus(Emprestimo e)
    {
        var atrasado = CalcularDiasDeAtraso(e) > 0;

        if (e.DataDevolucao is not null)
            return atrasado ? "Devolvido com atraso" : "Devolvido no prazo";

        return atrasado ? "Atrasado" : "Em andamento";
    }

    public static EmprestimoRespostaDto ParaResposta(Emprestimo e)
    {
        var dias = CalcularDiasDeAtraso(e);
        return new EmprestimoRespostaDto(
            e.Id, e.AlunoId, e.Aluno?.Nome ?? "", e.Aluno?.Ra ?? "",
            e.LivroId, e.Livro?.Titulo ?? "",
            e.DataEmprestimo, e.DataPrevistaDevolucao, e.DataDevolucao, e.Observacao,
            CalcularStatus(e), dias, dias * MultaPorDia);
    }

    private IQueryable<Emprestimo> ConsultaCompleta() =>
        _db.Emprestimos.Include(e => e.Aluno).Include(e => e.Livro);

    private async Task<List<string>> ValidarAsync(EmprestimoDto dto, Emprestimo? atual)
    {
        var erros = new List<string>();
        var idAtual = atual?.Id;

        // Aluno e livro precisam existir (senão o banco daria erro de FK = 500).
        Aluno? aluno = null;
        Livro? livro = null;

        if (dto.AlunoId is null)
            erros.Add("Selecione o aluno.");
        else if ((aluno = await _db.Alunos.FindAsync(dto.AlunoId.Value)) is null)
            erros.Add($"Aluno {dto.AlunoId} não existe.");

        if (dto.LivroId is null)
            erros.Add("Selecione o livro.");
        else if ((livro = await _db.Livros.FindAsync(dto.LivroId.Value)) is null)
            erros.Add($"Livro {dto.LivroId} não existe.");

        // Regras de datas da BIBLIOTECA (prazo de até 14 dias, devolução depois do empréstimo)
        erros.AddRange(ValidadorEmprestimo.ValidarDatas(dto.DataEmprestimo, dto.DataPrevistaDevolucao, dto.DataDevolucao).Erros);

        if (dto.Observacao?.Length > 500)
            erros.Add("A observação pode ter no máximo 500 caracteres.");

        if (aluno is null || livro is null) return erros;

        // Regra de negócio: carteirinha válida na data do empréstimo (reaproveita a regra 4).
        if (dto.DataEmprestimo is not null)
            erros.AddRange(ValidadorAluno.ValidarValidadeCarteirinha(aluno.ValidadeCarteirinha, dto.DataEmprestimo.Value).Erros
                .Select(e => $"{aluno.Nome}: {e}"));

        // As regras de limite e disponibilidade só valem para quem vai ficar COM o livro
        // (empréstimo em aberto) e quando o empréstimo é novo ou passou a ficar em aberto.
        var vaiFicarEmAberto = dto.DataDevolucao is null;
        var jaContavaNoLimite = atual is not null && atual.DataDevolucao is null;

        if (vaiFicarEmAberto)
        {
            var emAbertoDoAluno = await _db.Emprestimos.CountAsync(e =>
                e.AlunoId == aluno.Id && e.DataDevolucao == null && e.Id != idAtual);
            erros.AddRange(ValidadorEmprestimo.ValidarLimiteDoAluno(emAbertoDoAluno).Erros);

            var emprestadosDoLivro = await _db.Emprestimos.CountAsync(e =>
                e.LivroId == livro.Id && e.DataDevolucao == null && e.Id != idAtual);
            erros.AddRange(ValidadorEmprestimo.ValidarDisponibilidade(livro.QuantidadeExemplares, emprestadosDoLivro).Erros);

            // Regra de negócio: quem está com livro atrasado não pega livro novo.
            if (!jaContavaNoLimite)
            {
                var hoje = DateTime.Today;
                var temAtraso = await _db.Emprestimos.AnyAsync(e =>
                    e.AlunoId == aluno.Id && e.DataDevolucao == null && e.DataPrevistaDevolucao < hoje && e.Id != idAtual);
                if (temAtraso)
                    erros.Add($"{aluno.Nome} está com livro em atraso. Regularize a devolução antes de um novo empréstimo.");
            }
        }

        return erros;
    }

    private static void Preencher(Emprestimo emprestimo, EmprestimoDto dto)
    {
        emprestimo.AlunoId = dto.AlunoId!.Value;
        emprestimo.LivroId = dto.LivroId!.Value;
        emprestimo.DataEmprestimo = dto.DataEmprestimo!.Value.Date;
        emprestimo.DataPrevistaDevolucao = dto.DataPrevistaDevolucao!.Value.Date;
        emprestimo.DataDevolucao = dto.DataDevolucao?.Date;
        emprestimo.Observacao = string.IsNullOrWhiteSpace(dto.Observacao) ? null : dto.Observacao.Trim();
    }
}
