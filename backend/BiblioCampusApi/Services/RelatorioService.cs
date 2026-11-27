using Microsoft.EntityFrameworkCore;
using BiblioCampusApi.Dados;
using BiblioCampusApi.Modelos;
using BiblioCampusApi.Modelos.Dtos;

namespace BiblioCampusApi.Services;

public interface IRelatorioService
{
    Task<ResultadoServico<RelatorioDevolucoesDto>> CalcularDevolucoesAsync(DateTime? inicio, DateTime? fim);
}

/// <summary>
/// Relatório de devoluções:
/// - taxa de devolução no prazo = devolvidos no prazo ÷ devolvidos × 100
/// - multa = R$ 1,00 por dia de atraso (inclui quem ainda está com o livro atrasado)
/// - ranking dos livros mais emprestados
/// O período filtra pela DATA DO EMPRÉSTIMO.
/// </summary>
public class RelatorioService : IRelatorioService
{
    private readonly AppDbContext _db;

    public RelatorioService(AppDbContext db) => _db = db;

    public async Task<ResultadoServico<RelatorioDevolucoesDto>> CalcularDevolucoesAsync(DateTime? inicio, DateTime? fim)
    {
        if (inicio is not null && fim is not null && inicio.Value.Date > fim.Value.Date)
            return ResultadoServico<RelatorioDevolucoesDto>.Invalido("A data inicial não pode ser maior que a data final.");

        var consulta = _db.Emprestimos.Include(e => e.Aluno).Include(e => e.Livro).AsQueryable();

        if (inicio is not null)
        {
            var dataInicio = inicio.Value.Date;
            consulta = consulta.Where(e => e.DataEmprestimo >= dataInicio);
        }

        if (fim is not null)
        {
            var dataFimExclusiva = fim.Value.Date.AddDays(1);
            consulta = consulta.Where(e => e.DataEmprestimo < dataFimExclusiva);
        }

        // Volume pequeno: calculamos em memória.
        var emprestimos = await consulta.ToListAsync();

        var devolvidos = emprestimos.Where(e => e.DataDevolucao is not null).ToList();
        var noPrazo = devolvidos.Count(e => EmprestimoService.CalcularDiasDeAtraso(e) == 0);
        var emAberto = emprestimos.Where(e => e.DataDevolucao is null).ToList();

        var maisEmprestados = emprestimos
            .GroupBy(e => new { e.LivroId, Titulo = e.Livro?.Titulo ?? "", Autor = e.Livro?.Autor ?? "" })
            .Select(g => new LivroMaisEmprestadoDto(g.Key.LivroId, g.Key.Titulo, g.Key.Autor, g.Count()))
            .OrderByDescending(l => l.TotalEmprestimos)
            .ThenBy(l => l.Titulo)
            .Take(5)
            .ToList();

        var porAluno = emprestimos
            .GroupBy(e => new { e.AlunoId, Nome = e.Aluno?.Nome ?? "", Ra = e.Aluno?.Ra ?? "" })
            .Select(g => new AlunoAtrasoDto(
                g.Key.AlunoId, g.Key.Nome, g.Key.Ra,
                g.Count(),
                g.Count(e => EmprestimoService.CalcularDiasDeAtraso(e) > 0),
                g.Sum(Multa)))
            .OrderByDescending(a => a.Multa)
            .ThenBy(a => a.Nome)
            .ToList();

        var relatorio = new RelatorioDevolucoesDto(
            inicio?.Date, fim?.Date,
            TotalEmprestimos: emprestimos.Count,
            Devolvidos: devolvidos.Count,
            DevolvidosNoPrazo: noPrazo,
            DevolvidosComAtraso: devolvidos.Count - noPrazo,
            EmAberto: emAberto.Count,
            EmAbertoAtrasados: emAberto.Count(e => EmprestimoService.CalcularDiasDeAtraso(e) > 0),
            TaxaNoPrazoPercentual: devolvidos.Count == 0 ? 0 : Math.Round(noPrazo * 100m / devolvidos.Count, 1),
            MultaPorDia: EmprestimoService.MultaPorDia,
            MultaTotal: emprestimos.Sum(Multa),
            LivrosMaisEmprestados: maisEmprestados,
            PorAluno: porAluno);

        return ResultadoServico<RelatorioDevolucoesDto>.Sucesso(relatorio);
    }

    private static decimal Multa(Emprestimo e) => EmprestimoService.CalcularDiasDeAtraso(e) * EmprestimoService.MultaPorDia;
}
