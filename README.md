# BiblioCampus — Biblioteca Universitária

Sistema full-stack para a biblioteca da faculdade controlar **alunos, acervo de livros e empréstimos**, com prazo de devolução, multa por atraso e relatório de devoluções.

**Pilha:** Class Library + xUnit + NuGet local → ASP.NET Core Web API (.NET 10) + EF Core/SQLite + JWT → Angular 22 (standalone).

## 👥 Integrantes

- Eduardo Fascina Miranda
- Gabriel Maia
- João Pedro Pereira de Lima
- Matheus Vinicius Meneghello de Oliveira
- Otavio Sant Anna
- Victor Teruo Kiqumoto
- Vitor Augusto Santanna

## 🔑 Login padrão

| Usuário | Senha |
|---|---|
| `admin` | `Admin@123` |

---

## 1. Cenário

A biblioteca da faculdade controla os empréstimos em fichas e planilhas, e não sabe com facilidade **quem está com qual livro, quem está atrasado e quanto deve de multa**. O BiblioCampus centraliza:

- o cadastro de **alunos** (RA, CPF, validade da carteirinha);
- o cadastro do **acervo** (ISBN, título, autor e quantidade de exemplares);
- os **empréstimos** (data, prazo de devolução, devolução);
- o **relatório de devoluções**: % devolvidos no prazo, multas, livros mais emprestados e atrasos por aluno.

### Regras de validação (biblioteca `BiblioCampus.Validacao`)

| # | Entidade | Regra | Método |
|---|---|---|---|
| 1 | Aluno | Nome obrigatório, 3 a 100 caracteres | `ValidadorAluno.ValidarNome` |
| 2 | Aluno | CPF com dígitos verificadores válidos (aceita com ou sem pontuação) | `ValidadorAluno.ValidarCpf` |
| 3 | Aluno | RA com exatamente 8 números | `ValidadorAluno.ValidarRa` |
| 4 | Aluno | Carteirinha não pode estar vencida na data de referência | `ValidadorAluno.ValidarValidadeCarteirinha` |
| 5 | Livro | ISBN-13 válido (começa com 978/979 e dígito verificador correto) | `ValidadorLivro.ValidarIsbn` |
| 6 | Livro | Título (2 a 150) e autor (3 a 100) obrigatórios | `ValidadorLivro.ValidarTituloEAutor` |
| 7 | Livro | Quantidade de exemplares de 1 a 100 | `ValidadorLivro.ValidarExemplares` |
| 8 | Aluno | E-mail opcional; se informado, formato válido — *v1.1.0* | `ValidadorAluno.ValidarEmail` |
| 9 | Empréstimo | Datas obrigatórias; prazo de devolução de 0 a **14 dias** — *v1.1.0* | `ValidadorEmprestimo.ValidarPrazo` |
| 10 | Empréstimo | Devolução não pode ser antes do empréstimo — *v1.1.0* | `ValidadorEmprestimo.ValidarDevolucao` |
| 11 | Empréstimo | No máximo **3 empréstimos em aberto** por aluno — *v1.1.0* | `ValidadorEmprestimo.ValidarLimiteDoAluno` |
| 12 | Empréstimo | Só empresta se houver **exemplar disponível** — *v1.1.0* | `ValidadorEmprestimo.ValidarDisponibilidade` |

### Regras de negócio (Services da API)

| Regra | Onde |
|---|---|
| CPF e RA não podem se repetir entre alunos | `AlunoService.ValidarAsync` |
| ISBN não pode se repetir no acervo | `LivroService.ValidarAsync` |
| Não excluir aluno ou livro que tenha empréstimos no histórico | `AlunoService.ExcluirAsync`, `LivroService.ExcluirAsync` |
| Não reduzir os exemplares de um livro abaixo dos que estão emprestados | `LivroService.AtualizarAsync` |
| Aluno e livro do empréstimo precisam existir | `EmprestimoService.ValidarAsync` |
| A carteirinha precisa estar válida **na data do empréstimo** | `EmprestimoService.ValidarAsync` (reaproveita a regra 4) |
| Aluno com livro **em atraso** não pode fazer novo empréstimo | `EmprestimoService.ValidarAsync` |
| Multa de **R$ 1,00 por dia de atraso** | `EmprestimoService.MultaPorDia`, `CalcularDiasDeAtraso` |
| Status calculado pelas datas: *Em andamento, Atrasado, Devolvido no prazo, Devolvido com atraso* | `EmprestimoService.CalcularStatus` |
| Taxa no prazo = devolvidos até a data prevista ÷ devolvidos × 100 | `RelatorioService.CalcularDevolucoesAsync` |

## 2. Mapeamento das entidades

| Entidade | Atributo | Tipo C# | Regras / observações |
|---|---|---|---|
| **Aluno** | Id | `int` | PK |
| | Nome | `string` | Regra 1 |
| | Cpf | `string` | Regra 2 · salvo só com dígitos · único |
| | Ra | `string` | Regra 3 · único |
| | ValidadeCarteirinha | `DateTime` | Regra 4 |
| | Email | `string?` | Regra 8 · adicionado na migration 2 |
| | Emprestimos | `List<Emprestimo>` | lado **1** do 1:N |
| **Livro** | Id | `int` | PK |
| | Isbn | `string` | Regra 5 · salvo só com dígitos · único |
| | Titulo / Autor | `string` | Regra 6 |
| | QuantidadeExemplares | `int` | Regra 7 |
| | Emprestimos | `List<Emprestimo>` | lado **1** do 1:N |
| **Empréstimo** | Id | `int` | PK |
| | DataEmprestimo / DataPrevistaDevolucao | `DateTime` | Regra 9 |
| | DataDevolucao | `DateTime?` | Regra 10 · nulo = livro com o aluno |
| | Observacao | `string?` | máx. 500 · adicionado na migration 2 |
| | AlunoId → Aluno | `int` (FK) | lado **N** · regra 11 |
| | LivroId → Livro | `int` (FK) | lado **N** · regra 12 |
| **Usuario** | Id, Login, Nome, SenhaHash | — | Login único · senha com hash PBKDF2 |

Diagramas e justificativas das decisões técnicas (padrões de projeto, escolha de frameworks e metodologia ágil) em [`docs/arquitetura.md`](docs/arquitetura.md).

## 3. Onde cada requisito foi aplicado

| Req. | Conceito | Projeto | Arquivo | Classe / método |
|---|---|---|---|---|
| **R1** | Class Library (sem ASP.NET/EF) | `BiblioCampus.Validacao` | `BiblioCampus.Validacao.csproj` (sem PackageReference), `ValidadorAluno.cs`, `ValidadorLivro.cs`, `ValidadorEmprestimo.cs` | 12 regras em 3 entidades (tabela acima) |
| **R2** | Testes xUnit (AAA, `[Theory]` + `[InlineData]`) | `BiblioCampus.Validacao.Testes` | `ValidadorAlunoTestes.cs`, `ValidadorLivroTestes.cs`, `ValidadorEmprestimoTestes.cs` | 20 testes (43 casos). Ex.: `ValidarIsbn_ComIsbnValido_DeveSerValido` |
| **R3** | NuGet + SemVer | `backend/` | `nuget.config`, `FeedNuGetLocal/*.nupkg`, `BiblioCampusApi/BiblioCampusApi.csproj` | `PackageReference Include="BiblioCampus.Validacao" Version="1.1.0"`. Ver seção 5 |
| **R4** | Web API + DI | `BiblioCampusApi` | `Program.cs`, `Controllers/*`, `Services/*` | `AddScoped<IAlunoService, AlunoService>()`; construtor de `AlunosController` |
| **R5** | EF Core Code First + Migrations | `BiblioCampusApi` | `Dados/AppDbContext.cs`, `Migrations/` | `AppDbContext.OnModelCreating`; migrations `Inicial` e `EmailAlunoEObservacaoEmprestimo` |
| **R6** | CRUD + status HTTP | `BiblioCampusApi` | `Controllers/AlunosController.cs`, `LivrosController.cs`, `EmprestimosController.cs`, `BaseApiController.cs` | 200 `Listar/Obter` · 201 + Location `CreatedAtAction` · 204 `Atualizar/Excluir` · 400/404 `Falha()` |
| **R7** | JWT | `BiblioCampusApi` | `Controllers/AuthController.cs`, `Services/AuthService.cs`, `Program.cs`, `appsettings.json` | `AuthService.LoginAsync` gera o token; `[Authorize]` em POST/PUT/DELETE; `Jwt:ExpiracaoMinutos = 60` |
| **R8** | Angular standalone | `frontend` | `src/app/servicos/*.service.ts`, `src/app/paginas/*` | CRUD de Alunos, Livros e Empréstimos; relacionamento em `paginas/alunos/aluno-detalhe.ts` |
| **R9** | Integração front ↔ back | `frontend` + `BiblioCampusApi` | `paginas/login/login.ts`, `interceptors/auth.interceptor.ts`, `guardas/auth.guard.ts`, `componentes/caixa-erros.ts`; CORS em `Program.cs` | `authInterceptor`, `authGuard`, política `"Frontend"` |
| Extra | Relatório / cálculo | ambos | `Services/RelatorioService.cs`, `paginas/relatorio/relatorio-devolucoes.ts` | `GET /api/relatorios/devolucoes?inicio=&fim=` |
| Extra | Seed | `BiblioCampusApi` | `Dados/DadosIniciais.cs` | 4 alunos, 5 livros, 14 empréstimos, usuário `admin` |
| Extra | Nunca 500 para entrada do usuário | `BiblioCampusApi` | `Program.cs` | `InvalidModelStateResponseFactory` (JSON malformado → 400) e `UseExceptionHandler` |

## 4. Como executar do zero

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org) **22.22.3+**, **24.15+** ou **26+** (exigência do Angular 22)
- Ferramenta do EF (uma vez só): `dotnet tool install --global dotnet-ef`

### Passo a passo

```bash
# 1) Testes da biblioteca
cd backend
dotnet test

# 2) API (http://localhost:5080)
cd BiblioCampusApi
dotnet ef database update
dotnet run

# 3) Front-end (http://localhost:4200) — em outro terminal
cd frontend
npm install
npx ng serve
```

Abra **http://localhost:4200** e entre com `admin` / `Admin@123`.

> A API também aplica as migrations e o seed sozinha ao iniciar, então o `dotnet ef database update` pode ser pulado. Os dados ficam em `backend/BiblioCampusApi/bibliocampus.db` e **sobrevivem ao reinício**. Para voltar ao estado inicial, pare a API e apague esse arquivo.

Para testar a API sem o front, use `backend/BiblioCampusApi/BiblioCampusApi.http` (roteiro com 401, 400, 404, 201 etc.).

## 5. Pacote NuGet e versionamento (SemVer)

| Versão | O que mudou | Tipo |
|---|---|---|
| **1.0.0** | `ValidadorAluno` (regras 1–4) e `ValidadorLivro` (regras 5–7) | versão inicial |
| **1.1.0** | Novo `ValidadorEmprestimo` (regras 9–12), novo `ValidarEmail` e **nova sobrecarga** `Validar(..., email)` | **MINOR**: só adiciona, nada quebra quem usa a 1.0.0 |

Uma mudança que alterasse ou removesse um método existente seria **MAJOR** (2.0.0); uma correção sem mudar a API pública seria **PATCH** (1.1.1).

Gerar uma nova versão:

```bash
cd backend
# 1) altere <Version> em BiblioCampus.Validacao/BiblioCampus.Validacao.csproj (ex.: 1.1.1)
dotnet pack BiblioCampus.Validacao -c Release -o FeedNuGetLocal
# 2) atualize a versão no PackageReference de BiblioCampusApi/BiblioCampusApi.csproj
```

> Atenção: nunca reempacote **a mesma versão** com código diferente. O NuGet guarda cópia em cache e vai continuar usando a antiga. Se precisar, rode `dotnet nuget locals all --clear`.

## 6. Endpoints

| Método | Rota | Auth | Sucesso | Erros |
|---|---|---|---|---|
| POST | `/api/auth/login` | — | 200 (token) | 400, 401 |
| GET | `/api/alunos` · `/api/livros` · `/api/emprestimos` | — | 200 | — |
| GET | `/api/{recurso}/{id}` | — | 200 | 404 |
| GET | `/api/alunos/{id}/emprestimos` | — | 200 | 404 |
| POST | `/api/{recurso}` | JWT | 201 + Location | 400, 401 |
| PUT | `/api/{recurso}/{id}` | JWT | 204 | 400, 401, 404 |
| DELETE | `/api/{recurso}/{id}` | JWT | 204 | 400, 401, 404 |
| POST | `/api/emprestimos/{id}/devolucao` | JWT | 200 | 400, 401, 404 |
| GET | `/api/relatorios/devolucoes?inicio=&fim=` | — | 200 | 400 |

Formato de erro: `{ "mensagem": "Dados inválidos.", "erros": ["ISBN inválido...", "..."] }`

## 7. Estrutura

```
BiblioCampus/
├── README.md
├── docs/arquitetura.md
├── backend/
│   ├── BiblioCampus.slnx
│   ├── nuget.config
│   ├── FeedNuGetLocal/                  BiblioCampus.Validacao 1.0.0 e 1.1.0
│   ├── BiblioCampus.Validacao/          Class Library
│   ├── BiblioCampus.Validacao.Testes/   xUnit
│   └── BiblioCampusApi/
│       ├── Program.cs                   DI, EF Core, JWT, CORS
│       ├── Controllers/
│       ├── Services/
│       ├── Dados/                       AppDbContext + seed
│       ├── Modelos/                     entidades e DTOs
│       └── Migrations/
└── frontend/src/app/
    ├── servicos/
    ├── interceptors/
    ├── guardas/
    ├── componentes/
    └── paginas/
```
