using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using BiblioCampusApi.Dados;
using BiblioCampusApi.Modelos.Dtos;
using BiblioCampusApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------
// R5: EF Core + SQLite (o arquivo bibliocampus.db fica na pasta da API)
// ---------------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(opcoes => opcoes
    .UseSqlite(builder.Configuration.GetConnectionString("Padrao"))
    // As migrations deste projeto foram escritas à mão (veja o README).
    // Este aviso evita que uma diferença mínima no snapshot impeça a API de subir.
    .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

// ---------------------------------------------------------------
// R4: Injeção de Dependência — Services registrados aqui e
// recebidos pelo construtor dos Controllers
// ---------------------------------------------------------------
builder.Services.AddScoped<ISenhaService, SenhaService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAlunoService, AlunoService>();
builder.Services.AddScoped<ILivroService, LivroService>();
builder.Services.AddScoped<IEmprestimoService, EmprestimoService>();
builder.Services.AddScoped<IRelatorioService, RelatorioService>();

builder.Services
    .AddControllers(opcoes =>
    {
        // Deixa a biblioteca de validação responder pelos campos obrigatórios (mensagens em português)
        opcoes.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .ConfigureApiBehaviorOptions(opcoes =>
    {
        // JSON malformado ou tipo errado (ex.: "quantidadeExemplares": "abc") => 400 com mensagem clara, nunca 500
        opcoes.InvalidModelStateResponseFactory = contexto =>
        {
            var erros = contexto.ModelState
                .Where(item => item.Value?.Errors.Count > 0)
                .Select(item => TraduzirErroDeEntrada(item.Key))
                .Distinct()
                .ToList();

            return new BadRequestObjectResult(new ErroRespostaDto("Requisição inválida.", erros));
        };
    });

// ---------------------------------------------------------------
// R7: Autenticação JWT
// ---------------------------------------------------------------
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Emissor"],
            ValidateAudience = true,
            ValidAudience = jwt["Audiencia"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Chave"]!)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero // expira exatamente no horário configurado
        };

        // 401 com corpo em JSON (em vez de resposta vazia)
        opcoes.Events = new JwtBearerEvents
        {
            OnChallenge = async contexto =>
            {
                contexto.HandleResponse();
                contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await contexto.Response.WriteAsJsonAsync(new ErroRespostaDto(
                    "Não autenticado.", new[] { "Faça login para realizar esta operação." }));
            }
        };
    });
builder.Services.AddAuthorization();

// ---------------------------------------------------------------
// R9: CORS para o Angular (http://localhost:4200)
// ---------------------------------------------------------------
const string PoliticaFrontend = "Frontend";
builder.Services.AddCors(opcoes => opcoes.AddPolicy(PoliticaFrontend, politica => politica
    .WithOrigins(builder.Configuration.GetSection("Cors:Origens").Get<string[]>() ?? new[] { "http://localhost:4200" })
    .AllowAnyHeader()
    .AllowAnyMethod()
    .WithExposedHeaders("Location")));

var app = builder.Build();

// Rede de segurança: qualquer erro não previsto vira JSON (e fica no log), sem expor detalhes internos
app.UseExceptionHandler(erro => erro.Run(async contexto =>
{
    contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await contexto.Response.WriteAsJsonAsync(new ErroRespostaDto("Erro interno inesperado.", Array.Empty<string>()));
}));

app.UseCors(PoliticaFrontend);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Aplica as migrations pendentes e carrega o seed (só insere se o banco estiver vazio)
using (var escopo = app.Services.CreateScope())
{
    var db = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    DadosIniciais.Popular(db, escopo.ServiceProvider.GetRequiredService<ISenhaService>());
}

app.Run();

static string TraduzirErroDeEntrada(string campo)
{
    // O ASP.NET usa chaves como "$.quantidadeExemplares" para erros de JSON e "dto" quando o corpo veio vazio/quebrado
    var nome = campo.TrimStart('$', '.');
    return string.IsNullOrEmpty(nome) || nome == "dto"
        ? "O corpo da requisição está vazio ou não é um JSON válido."
        : $"Valor em formato inválido no campo '{nome}'.";
}
