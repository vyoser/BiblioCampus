using Microsoft.EntityFrameworkCore;
using BiblioCampus.Validacao;
using BiblioCampusApi.Dados;
using BiblioCampusApi.Modelos;
using BiblioCampusApi.Modelos.Dtos;

namespace BiblioCampusApi.Services;

public interface ILivroService
{
    Task<List<LivroRespostaDto>> ListarAsync();
    Task<ResultadoServico<LivroRespostaDto>> ObterAsync(int id);
    Task<ResultadoServico<LivroRespostaDto>> CriarAsync(LivroDto dto);
    Task<ResultadoServico<LivroRespostaDto>> AtualizarAsync(int id, LivroDto dto);
    Task<ResultadoServico<bool>> ExcluirAsync(int id);
}

public class LivroService : ILivroService
{
    private readonly AppDbContext _db;

    public LivroService(AppDbContext db) => _db = db;

    public async Task<List<LivroRespostaDto>> ListarAsync()
    {
        return await _db.Livros
            .OrderBy(l => l.Titulo)
            .Select(l => new LivroRespostaDto(
                l.Id, l.Isbn, l.Titulo, l.Autor, l.QuantidadeExemplares,
                l.Emprestimos.Count(e => e.DataDevolucao == null),
                l.QuantidadeExemplares - l.Emprestimos.Count(e => e.DataDevolucao == null)))
            .ToListAsync();
    }

    public async Task<ResultadoServico<LivroRespostaDto>> ObterAsync(int id)
    {
        var dto = await _db.Livros
            .Where(l => l.Id == id)
            .Select(l => new LivroRespostaDto(
                l.Id, l.Isbn, l.Titulo, l.Autor, l.QuantidadeExemplares,
                l.Emprestimos.Count(e => e.DataDevolucao == null),
                l.QuantidadeExemplares - l.Emprestimos.Count(e => e.DataDevolucao == null)))
            .FirstOrDefaultAsync();

        return dto is null
            ? ResultadoServico<LivroRespostaDto>.NaoEncontrado($"Livro {id} não encontrado.")
            : ResultadoServico<LivroRespostaDto>.Sucesso(dto);
    }

    public async Task<ResultadoServico<LivroRespostaDto>> CriarAsync(LivroDto dto)
    {
        var erros = await ValidarAsync(dto, idAtual: null);
        if (erros.Count > 0) return ResultadoServico<LivroRespostaDto>.Invalido(erros);

        var livro = new Livro();
        Preencher(livro, dto);

        _db.Livros.Add(livro);
        await _db.SaveChangesAsync();

        return await ObterAsync(livro.Id);
    }

    public async Task<ResultadoServico<LivroRespostaDto>> AtualizarAsync(int id, LivroDto dto)
    {
        var livro = await _db.Livros.FindAsync(id);
        if (livro is null)
            return ResultadoServico<LivroRespostaDto>.NaoEncontrado($"Livro {id} não encontrado.");

        var erros = await ValidarAsync(dto, idAtual: id);

        // Regra de negócio: não reduzir os exemplares abaixo dos que estão emprestados agora.
        if (erros.Count == 0)
        {
            var emprestados = await _db.Emprestimos.CountAsync(e => e.LivroId == id && e.DataDevolucao == null);
            if (dto.QuantidadeExemplares < emprestados)
                erros.Add($"Existem {emprestados} exemplar(es) emprestado(s); a quantidade não pode ser menor que isso.");
        }

        if (erros.Count > 0) return ResultadoServico<LivroRespostaDto>.Invalido(erros);

        Preencher(livro, dto);
        await _db.SaveChangesAsync();

        return await ObterAsync(id);
    }

    public async Task<ResultadoServico<bool>> ExcluirAsync(int id)
    {
        var livro = await _db.Livros.FindAsync(id);
        if (livro is null)
            return ResultadoServico<bool>.NaoEncontrado($"Livro {id} não encontrado.");

        var qtd = await _db.Emprestimos.CountAsync(e => e.LivroId == id);
        if (qtd > 0)
            return ResultadoServico<bool>.Invalido(
                $"Não é possível excluir: o livro possui {qtd} empréstimo(s) no histórico.");

        _db.Livros.Remove(livro);
        await _db.SaveChangesAsync();
        return ResultadoServico<bool>.Sucesso(true);
    }

    private async Task<List<string>> ValidarAsync(LivroDto dto, int? idAtual)
    {
        var erros = ValidadorLivro.Validar(dto.Isbn, dto.Titulo, dto.Autor, dto.QuantidadeExemplares).Erros.ToList();
        if (erros.Count > 0) return erros;

        var isbn = Normalizador.SomenteDigitos(dto.Isbn);
        if (await _db.Livros.AnyAsync(l => l.Isbn == isbn && l.Id != idAtual))
            erros.Add("Já existe um livro cadastrado com este ISBN.");

        return erros;
    }

    private static void Preencher(Livro livro, LivroDto dto)
    {
        livro.Isbn = Normalizador.SomenteDigitos(dto.Isbn);
        livro.Titulo = dto.Titulo!.Trim();
        livro.Autor = dto.Autor!.Trim();
        livro.QuantidadeExemplares = dto.QuantidadeExemplares!.Value;
    }
}
