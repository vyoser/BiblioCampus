using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BiblioCampusApi.Modelos.Dtos;
using BiblioCampusApi.Services;

namespace BiblioCampusApi.Controllers;

[Route("api/alunos")]
public class AlunosController : BaseApiController
{
    private readonly IAlunoService _service;

    public AlunosController(IAlunoService service) => _service = service;

    [HttpGet] // 200
    public async Task<ActionResult<List<AlunoRespostaDto>>> Listar() => Ok(await _service.ListarAsync());

    [HttpGet("{id:int}")] // 200 ou 404
    public async Task<ActionResult<AlunoRespostaDto>> Obter(int id)
    {
        var resultado = await _service.ObterAsync(id);
        return resultado.Tipo == TipoResultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    /// <summary>Relacionamento 1:N: empréstimos de um aluno.</summary>
    [HttpGet("{id:int}/emprestimos")] // 200 ou 404
    public async Task<ActionResult<List<EmprestimoRespostaDto>>> Emprestimos(int id)
    {
        var resultado = await _service.ListarEmprestimosAsync(id);
        return resultado.Tipo == TipoResultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    [Authorize]
    [HttpPost] // 201 + Location, ou 400
    public async Task<ActionResult<AlunoRespostaDto>> Criar(AlunoDto dto)
    {
        var resultado = await _service.CriarAsync(dto);
        if (resultado.Tipo != TipoResultado.Sucesso) return Falha(resultado);

        return CreatedAtAction(nameof(Obter), new { id = resultado.Dados!.Id }, resultado.Dados);
    }

    [Authorize]
    [HttpPut("{id:int}")] // 204, 400 ou 404
    public async Task<IActionResult> Atualizar(int id, AlunoDto dto)
    {
        var resultado = await _service.AtualizarAsync(id, dto);
        return resultado.Tipo == TipoResultado.Sucesso ? NoContent() : Falha(resultado);
    }

    [Authorize]
    [HttpDelete("{id:int}")] // 204, 400 (tem empréstimos) ou 404
    public async Task<IActionResult> Excluir(int id)
    {
        var resultado = await _service.ExcluirAsync(id);
        return resultado.Tipo == TipoResultado.Sucesso ? NoContent() : Falha(resultado);
    }
}
