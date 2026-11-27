using Microsoft.AspNetCore.Mvc;
using BiblioCampusApi.Modelos.Dtos;
using BiblioCampusApi.Services;

namespace BiblioCampusApi.Controllers;

/// <summary>
/// Base dos controllers: só traduz o resultado do Service em código HTTP.
/// Nenhuma regra de negócio aqui.
/// </summary>
[ApiController]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    protected ActionResult Falha<T>(ResultadoServico<T> resultado) => resultado.Tipo switch
    {
        TipoResultado.NaoEncontrado => NotFound(new ErroRespostaDto("Registro não encontrado.", resultado.Erros)),
        TipoResultado.NaoAutorizado => Unauthorized(new ErroRespostaDto("Não autorizado.", resultado.Erros)),
        _ => BadRequest(new ErroRespostaDto("Dados inválidos.", resultado.Erros))
    };
}
