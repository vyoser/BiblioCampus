using Microsoft.AspNetCore.Mvc;
using BiblioCampusApi.Modelos.Dtos;
using BiblioCampusApi.Services;

namespace BiblioCampusApi.Controllers;

[Route("api/relatorios")]
public class RelatoriosController : BaseApiController
{
    private readonly IRelatorioService _service;

    public RelatoriosController(IRelatorioService service) => _service = service;

    /// <summary>
    /// Devoluções por período (filtra pela data do empréstimo).
    /// Ex.: GET /api/relatorios/devolucoes?inicio=2026-11-01&amp;fim=2026-11-30
    /// </summary>
    [HttpGet("devolucoes")]
    public async Task<ActionResult<RelatorioDevolucoesDto>> Devolucoes([FromQuery] DateTime? inicio, [FromQuery] DateTime? fim)
    {
        var resultado = await _service.CalcularDevolucoesAsync(inicio, fim);
        return resultado.Tipo == TipoResultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }
}
