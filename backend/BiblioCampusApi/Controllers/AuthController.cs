using Microsoft.AspNetCore.Mvc;
using BiblioCampusApi.Modelos.Dtos;
using BiblioCampusApi.Services;

namespace BiblioCampusApi.Controllers;

[Route("api/auth")]
public class AuthController : BaseApiController
{
    private readonly IAuthService _authService;

    // R4: o service chega pelo construtor (injeção de dependência)
    public AuthController(IAuthService authService) => _authService = authService;

    /// <summary>R7: recebe login/senha e devolve o token JWT.</summary>
    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
    {
        var resultado = await _authService.LoginAsync(dto);
        return resultado.Tipo == TipoResultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }
}
