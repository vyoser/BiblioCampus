using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using BiblioCampusApi.Dados;
using BiblioCampusApi.Modelos.Dtos;

namespace BiblioCampusApi.Services;

// ------------------------------------------------------------------
// Hash de senha (PBKDF2, já vem no .NET, sem pacote extra)
// ------------------------------------------------------------------
public interface ISenhaService
{
    string GerarHash(string senha);
    bool Verificar(string senha, string hashSalvo);
}

public class SenhaService : ISenhaService
{
    private const int Iteracoes = 100_000;
    private const int TamanhoSalt = 16;
    private const int TamanhoHash = 32;

    // Formato salvo: iteracoes.saltBase64.hashBase64
    public string GerarHash(string senha)
    {
        var salt = RandomNumberGenerator.GetBytes(TamanhoSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, Iteracoes, HashAlgorithmName.SHA256, TamanhoHash);
        return $"{Iteracoes}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string senha, string hashSalvo)
    {
        var partes = hashSalvo.Split('.');
        if (partes.Length != 3 || !int.TryParse(partes[0], out var iteracoes)) return false;

        var salt = Convert.FromBase64String(partes[1]);
        var hashEsperado = Convert.FromBase64String(partes[2]);
        var hashCalculado = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, hashEsperado.Length);

        // Comparação em tempo constante (evita ataque de tempo)
        return CryptographicOperations.FixedTimeEquals(hashCalculado, hashEsperado);
    }
}

// ------------------------------------------------------------------
// Login + geração do token JWT (R7)
// ------------------------------------------------------------------
public interface IAuthService
{
    Task<ResultadoServico<TokenDto>> LoginAsync(LoginDto dto);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly ISenhaService _senhaService;
    private readonly IConfiguration _configuracao;

    public AuthService(AppDbContext db, ISenhaService senhaService, IConfiguration configuracao)
    {
        _db = db;
        _senhaService = senhaService;
        _configuracao = configuracao;
    }

    public async Task<ResultadoServico<TokenDto>> LoginAsync(LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Senha))
            return ResultadoServico<TokenDto>.Invalido("Informe login e senha.");

        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Login == dto.Login.Trim());

        // Mesma mensagem para "usuário não existe" e "senha errada": não damos pista a quem tenta adivinhar.
        if (usuario is null || !_senhaService.Verificar(dto.Senha, usuario.SenhaHash))
            return ResultadoServico<TokenDto>.NaoAutorizado("Login ou senha incorretos.");

        var jwt = _configuracao.GetSection("Jwt");
        var minutos = jwt.GetValue<int>("ExpiracaoMinutos");
        var expiraEm = DateTime.UtcNow.AddMinutes(minutos);
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Chave"]!));

        var descritor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Login),
                new Claim(JwtRegisteredClaimNames.Name, usuario.Nome)
            }),
            Issuer = jwt["Emissor"],
            Audience = jwt["Audiencia"],
            Expires = expiraEm, // tempo de expiração configurado no appsettings.json
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descritor);
        return ResultadoServico<TokenDto>.Sucesso(new TokenDto(token, expiraEm, usuario.Nome));
    }
}
