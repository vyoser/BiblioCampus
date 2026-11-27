using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BiblioCampusApi.Modelos.Dtos;
using BiblioCampusApi.Services;

namespace BiblioCampusApi.Controllers;

[Route("api/livros")]
public class LivrosController : BaseApiController
{
    private readonly ILivroService _service;

    public LivrosController(ILivroService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<LivroRespostaDto>>> Listar() => Ok(await _service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LivroRespostaDto>> Obter(int id)
    {
        var resultado = await _service.ObterAsync(id);
        return resultado.Tipo == TipoResultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<LivroRespostaDto>> Criar(LivroDto dto)
    {
        var resultado = await _service.CriarAsync(dto);
        if (resultado.Tipo != TipoResultado.Sucesso) return Falha(resultado);

        return CreatedAtAction(nameof(Obter), new { id = resultado.Dados!.Id }, resultado.Dados);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, LivroDto dto)
    {
        var resultado = await _service.AtualizarAsync(id, dto);
        return resultado.Tipo == TipoResultado.Sucesso ? NoContent() : Falha(resultado);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var resultado = await _service.ExcluirAsync(id);
        return resultado.Tipo == TipoResultado.Sucesso ? NoContent() : Falha(resultado);
    }
}
