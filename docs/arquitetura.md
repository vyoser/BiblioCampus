# Arquitetura — BiblioCampus

> Os diagramas estão em Mermaid: o GitHub desenha automaticamente ao abrir este arquivo.

## 1. Camadas do sistema

```mermaid
flowchart LR
    subgraph Front["Front-end · Angular (standalone) · localhost:4200"]
        P[Páginas<br/>paginas/*] --> S[Services HttpClient<br/>servicos/*]
        S --> I[authInterceptor<br/>anexa o JWT]
        G[authGuard<br/>bloqueia rotas sem login] -.-> P
    end

    I -- "HTTP + JSON<br/>Authorization: Bearer ..." --> C

    subgraph Back["Back-end · ASP.NET Core Web API · localhost:5080"]
        C[Controllers<br/>só recebem e respondem] --> SV[Services<br/>regras de negócio]
        SV --> V[[BiblioCampus.Validacao<br/>pacote NuGet 1.1.0]]
        SV --> D[AppDbContext<br/>EF Core]
    end

    D --> DB[(SQLite<br/>bibliocampus.db)]

    subgraph Lib["Biblioteca (Class Library)"]
        V2[ValidadorAluno<br/>ValidadorLivro<br/>ValidadorEmprestimo] --> T[Testes xUnit]
        V2 -- dotnet pack --> F[(FeedNuGetLocal<br/>1.0.0 · 1.1.0)]
    end

    F -. PackageReference .-> V
```

**Quem faz o quê**

| Camada | Responsabilidade | Não pode |
|---|---|---|
| Biblioteca `BiblioCampus.Validacao` | Regras de **validação** de cada campo (CPF, RA, ISBN, prazo, limite, disponibilidade) | Depender de ASP.NET Core ou EF Core |
| Controllers | Receber a requisição, chamar o Service, devolver o status HTTP | Ter regra de negócio |
| Services | Regras de **negócio** (CPF/RA/ISBN únicos, não excluir com histórico, carteirinha válida no empréstimo, bloqueio de quem está em atraso, multa, relatório) | Conhecer HTTP |
| AppDbContext | Mapear as entidades para tabelas (Code First + Migrations) | — |
| Angular | Telas, chamadas à API, token, guarda de rota | Ter dado mockado |

## 2. Entidades e relacionamentos

```mermaid
erDiagram
    ALUNO ||--o{ EMPRESTIMO : "faz (1:N)"
    LIVRO ||--o{ EMPRESTIMO : "é emprestado em (1:N)"

    ALUNO {
        int Id PK
        string Nome
        string Cpf "único"
        string Ra "único, 8 dígitos"
        date ValidadeCarteirinha
        string Email "migration 2"
    }
    LIVRO {
        int Id PK
        string Isbn "único, ISBN-13"
        string Titulo
        string Autor
        int QuantidadeExemplares
    }
    EMPRESTIMO {
        int Id PK
        date DataEmprestimo
        date DataPrevistaDevolucao "máx. 14 dias"
        date DataDevolucao "nulo = com o aluno"
        string Observacao "migration 2"
        int AlunoId FK
        int LivroId FK
    }
    USUARIO {
        int Id PK
        string Login "único"
        string Nome
        string SenhaHash "PBKDF2"
    }
```

As chaves estrangeiras usam `DeleteBehavior.Restrict`: o banco não apaga empréstimos em cascata. O `AlunoService` e o `LivroService` verificam antes e devolvem **400** com mensagem clara.

## 3. Fluxo de uma requisição protegida (ex.: registrar empréstimo)

```mermaid
sequenceDiagram
    actor U as Bibliotecário
    participant A as Angular
    participant API as EmprestimosController
    participant S as EmprestimoService
    participant L as ValidadorEmprestimo (NuGet)
    participant DB as SQLite

    U->>A: Escolhe aluno e livro e clica em Salvar
    A->>API: POST /api/emprestimos + Bearer token (interceptor)
    alt sem token ou token vencido
        API-->>A: 401
        A->>A: logout() e volta ao login
    else token válido
        API->>S: CriarAsync(dto)
        S->>DB: aluno e livro existem? quantos em aberto?
        S->>L: ValidarDatas, ValidarLimiteDoAluno, ValidarDisponibilidade
        alt alguma regra violada
            S-->>API: Invalido(erros)
            API-->>A: 400 { mensagem, erros[] }
            A->>U: Mostra a caixa de erros
        else tudo certo
            S->>DB: INSERT
            S-->>API: Sucesso(emprestimo)
            API-->>A: 201 Created + Location
            A->>U: Volta para a lista
        end
    end
```

## 4. Decisões técnicas e justificativas

### 4.1 Padrões de projeto

| Padrão | Onde | Por quê |
|---|---|---|
| **Arquitetura em camadas** | Controllers → Services → DbContext | Cada camada tem uma responsabilidade; trocar o banco ou a tela não mexe na regra de negócio. |
| **Service Layer** | `Services/*Service.cs` | Concentra as regras de negócio num lugar só e deixa o Controller fino (exigência R4). |
| **Injeção de Dependência** | `Program.cs` (`AddScoped`) + construtores | Os Controllers dependem de **interfaces** (`IAlunoService`), não de classes concretas: facilita testar e trocar implementações. |
| **DTO (Data Transfer Object)** | `Modelos/Dtos/Dtos.cs` | A API não expõe a entidade do banco (o `SenhaHash` nunca sai); mudar o banco não quebra o contrato com o front. |
| **Result Object** | `ResultadoServico<T>` | O Service diz *o que* aconteceu (sucesso, inválido, não encontrado); o Controller só traduz em 200/201/204/400/404. Evita usar exceção para fluxo normal. |
| **Unit of Work / Repository** | `AppDbContext` (EF Core) | O `DbContext` já implementa esses dois padrões; criar repositórios por cima seria uma camada a mais sem ganho neste tamanho de projeto. |
| **Interceptor** e **Guard** | `auth.interceptor.ts`, `auth.guard.ts` | Tratam autenticação num ponto só, em vez de repetir o token em cada tela. |

### 4.2 Escolha de frameworks

| Escolha | Alternativas consideradas | Justificativa |
|---|---|---|
| **ASP.NET Core (.NET 10)** | Node/Express, Spring | Pedido pela disciplina; tipagem forte, DI nativa e .NET 10 é versão LTS (suporte longo). |
| **EF Core Code First** | Dapper, SQL à mão | As classes C# viram tabelas e as **migrations** guardam o histórico do banco junto com o código. |
| **SQLite** | SQL Server, PostgreSQL | Arquivo único, sem instalar servidor; ideal para demonstração. Em produção, bastaria trocar o provedor do EF. |
| **Biblioteca em pacote NuGet** | ProjectReference | A API depende de uma **versão** congelada (1.1.0), como acontece com pacotes de terceiros; a biblioteca pode evoluir sem quebrar quem a usa. |
| **Angular standalone + signals** | React, Angular com NgModule | Pedido pela disciplina; standalone é o padrão atual (sem NgModule) e signals atualizam a tela quando a API responde. |
| **JWT** | Sessão com cookie | A API não guarda estado de sessão; o token vai em cada requisição e expira sozinho (60 min). |

### 4.3 Metodologia ágil

O trabalho foi organizado em **duas sprints curtas**, no estilo Scrum, e cada incremento ficou registrado no projeto:

| Sprint | Entrega (incremento) | Rastro no projeto |
|---|---|---|
| **Sprint 1** | Cadastro de alunos e livros com as regras básicas | Pacote **1.0.0**, migration `Inicial`, tag `v1.0.0` no git |
| **Sprint 2** | Empréstimos, e-mail do aluno, observação, relatório de devoluções | Pacote **1.1.0**, migration `EmailAlunoEObservacaoEmprestimo`, tag `v1.1.0` |

- **Backlog**: as regras de validação e de negócio do README funcionaram como histórias de usuário (ex.: "como bibliotecário, quero impedir empréstimo de quem está em atraso").
- **Definição de pronto**: testes passando (`dotnet test`), API sem 500 para entrada inválida e funcionalidade visível na tela.
- **Entregas incrementais**: a cada sprint o sistema funcionava de ponta a ponta. Isso aparece no SemVer (1.0.0 → 1.1.0) e no histórico de migrations.

### 4.4 Outras decisões

| Decisão | Por quê |
|---|---|
| Status do empréstimo **calculado** | "Em andamento", "Atrasado", "Devolvido no prazo/com atraso" saem das datas, então nunca ficam desatualizados. |
| Multa calculada, não guardada | A multa muda todo dia enquanto o livro não volta; calcular na hora evita valor desatualizado. |
| Senha com PBKDF2 (nativo do .NET) | Nunca guardar senha em texto puro, sem depender de pacote extra. |
| SemVer 1.0.0 → **1.1.0** | Entraram funcionalidades novas (`ValidadorEmprestimo`, `ValidarEmail` e uma nova sobrecarga de `Validar`) **sem remover nem mudar** nada da 1.0.0 → MINOR. Mudar a assinatura do `Validar` antigo seria MAJOR (2.0.0). |
