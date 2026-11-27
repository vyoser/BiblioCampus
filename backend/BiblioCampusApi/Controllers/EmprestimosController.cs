using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BiblioCampusApi.Modelos.Dtos;
using BiblioCampusApi.Services;

namespace BiblioCampusApi.Controllers;

[Route("api/emprestimos")]
public class EmprestimosController : BaseApiController
{
    private readonly IEmprestimoService _service;

    public EmprestimosController(IEmprestimoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<EmprestimoRespostaDto>>> Listar() => Ok(await _service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmprestimoRespostaDto>> Obter(int id)
    {
        var resultado = await _service.ObterAsync(id);
        return resultado.Tipo == TipoResultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<EmprestimoRespostaDto>> Criar(EmprestimoDto dto)
    {
        var resultado = await _service.CriarAsync(dto);
        if (resultado.Tipo != TipoResultado.Sucesso) return Falha(resultado);

        return CreatedAtAction(nameof(Obter), new { id = resultado.Dados!.Id }, resultado.Dados);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, EmprestimoDto dto)
    {
        var resultado = await _service.AtualizarAsync(id, dto);
        return resultado.Tipo == TipoResultado.Sucesso ? NoContent() : Falha(resultado);
    }

    /// <summary>Registra a devolução com a data de hoje (atalho usado pelo botão "Devolver").</summary>
    [Authorize]
    [HttpPost("{id:int}/devolucao")] // 200, 400 (já devolvido) ou 404
    public async Task<ActionResult<EmprestimoRespostaDto>> Devolver(int id)
    {
        var resultado = await _service.DevolverAsync(id);
        return resultado.Tipo == TipoResultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var resultado = await _service.ExcluirAsync(id);
        return resultado.Tipo == TipoResultado.Sucesso ? NoContent() : Falha(resultado);
    }
}
