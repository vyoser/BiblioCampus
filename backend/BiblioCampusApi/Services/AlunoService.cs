using Microsoft.EntityFrameworkCore;
using BiblioCampus.Validacao;
using BiblioCampusApi.Dados;
using BiblioCampusApi.Modelos;
using BiblioCampusApi.Modelos.Dtos;

namespace BiblioCampusApi.Services;

public interface IAlunoService
{
    Task<List<AlunoRespostaDto>> ListarAsync();
    Task<ResultadoServico<AlunoRespostaDto>> ObterAsync(int id);
    Task<ResultadoServico<AlunoRespostaDto>> CriarAsync(AlunoDto dto);
    Task<ResultadoServico<AlunoRespostaDto>> AtualizarAsync(int id, AlunoDto dto);
    Task<ResultadoServico<bool>> ExcluirAsync(int id);
    Task<ResultadoServico<List<EmprestimoRespostaDto>>> ListarEmprestimosAsync(int id);
}

public class AlunoService : IAlunoService
{
    private readonly AppDbContext _db;

    public AlunoService(AppDbContext db) => _db = db;

    public async Task<List<AlunoRespostaDto>> ListarAsync()
    {
        return await _db.Alunos
            .OrderBy(a => a.Nome)
            .Select(a => new AlunoRespostaDto(
                a.Id, a.Nome, a.Cpf, a.Ra, a.ValidadeCarteirinha, a.Email,
                a.Emprestimos.Count, a.Emprestimos.Count(e => e.DataDevolucao == null)))
            .ToListAsync();
    }

    public async Task<ResultadoServico<AlunoRespostaDto>> ObterAsync(int id)
    {
        var dto = await _db.Alunos
            .Where(a => a.Id == id)
            .Select(a => new AlunoRespostaDto(
                a.Id, a.Nome, a.Cpf, a.Ra, a.ValidadeCarteirinha, a.Email,
                a.Emprestimos.Count, a.Emprestimos.Count(e => e.DataDevolucao == null)))
            .FirstOrDefaultAsync();

        return dto is null
            ? ResultadoServico<AlunoRespostaDto>.NaoEncontrado($"Aluno {id} não encontrado.")
            : ResultadoServico<AlunoRespostaDto>.Sucesso(dto);
    }

    public async Task<ResultadoServico<AlunoRespostaDto>> CriarAsync(AlunoDto dto)
    {
        var erros = await ValidarAsync(dto, idAtual: null);
        if (erros.Count > 0) return ResultadoServico<AlunoRespostaDto>.Invalido(erros);

        var aluno = new Aluno();
        Preencher(aluno, dto);

        _db.Alunos.Add(aluno);
        await _db.SaveChangesAsync();

        return await ObterAsync(aluno.Id);
    }

    public async Task<ResultadoServico<AlunoRespostaDto>> AtualizarAsync(int id, AlunoDto dto)
    {
        var aluno = await _db.Alunos.FindAsync(id);
        if (aluno is null)
            return ResultadoServico<AlunoRespostaDto>.NaoEncontrado($"Aluno {id} não encontrado.");

        var erros = await ValidarAsync(dto, idAtual: id);
        if (erros.Count > 0) return ResultadoServico<AlunoRespostaDto>.Invalido(erros);

        Preencher(aluno, dto);
        await _db.SaveChangesAsync();

        return await ObterAsync(id);
    }

    public async Task<ResultadoServico<bool>> ExcluirAsync(int id)
    {
        var aluno = await _db.Alunos.FindAsync(id);
        if (aluno is null)
            return ResultadoServico<bool>.NaoEncontrado($"Aluno {id} não encontrado.");

        // Regra de negócio: não apagar o histórico de empréstimos.
        var qtd = await _db.Emprestimos.CountAsync(e => e.AlunoId == id);
        if (qtd > 0)
            return ResultadoServico<bool>.Invalido(
                $"Não é possível excluir: o aluno possui {qtd} empréstimo(s) no histórico.");

        _db.Alunos.Remove(aluno);
        await _db.SaveChangesAsync();
        return ResultadoServico<bool>.Sucesso(true);
    }

    public async Task<ResultadoServico<List<EmprestimoRespostaDto>>> ListarEmprestimosAsync(int id)
    {
        if (!await _db.Alunos.AnyAsync(a => a.Id == id))
            return ResultadoServico<List<EmprestimoRespostaDto>>.NaoEncontrado($"Aluno {id} não encontrado.");

        var emprestimos = await _db.Emprestimos
            .Include(e => e.Aluno)
            .Include(e => e.Livro)
            .Where(e => e.AlunoId == id)
            .OrderByDescending(e => e.DataEmprestimo)
            .ToListAsync();

        return ResultadoServico<List<EmprestimoRespostaDto>>.Sucesso(
            emprestimos.Select(EmprestimoService.ParaResposta).ToList());
    }

    // 1) regras de validação da BIBLIOTECA  2) regras de negócio que precisam do banco
    private async Task<List<string>> ValidarAsync(AlunoDto dto, int? idAtual)
    {
        var erros = ValidadorAluno.Validar(
            dto.Nome, dto.Cpf, dto.Ra, dto.ValidadeCarteirinha, DateTime.Today, dto.Email).Erros.ToList();
        if (erros.Count > 0) return erros;

        var cpf = Normalizador.SomenteDigitos(dto.Cpf);
        if (await _db.Alunos.AnyAsync(a => a.Cpf == cpf && a.Id != idAtual))
            erros.Add("Já existe um aluno cadastrado com este CPF.");

        var ra = dto.Ra!.Trim();
        if (await _db.Alunos.AnyAsync(a => a.Ra == ra && a.Id != idAtual))
            erros.Add("Já existe um aluno cadastrado com este RA.");

        return erros;
    }

    private static void Preencher(Aluno aluno, AlunoDto dto)
    {
        aluno.Nome = dto.Nome!.Trim();
        aluno.Cpf = Normalizador.SomenteDigitos(dto.Cpf);
        aluno.Ra = dto.Ra!.Trim();
        aluno.ValidadeCarteirinha = dto.ValidadeCarteirinha!.Value.Date;
        aluno.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim().ToLowerInvariant();
    }
}
