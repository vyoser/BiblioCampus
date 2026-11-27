using BiblioCampusApi.Modelos;
using BiblioCampusApi.Services;

namespace BiblioCampusApi.Dados;

/// <summary>
/// Seed: popula o banco na primeira execução para agilizar a demonstração.
/// Só insere se as tabelas estiverem vazias, então reiniciar a API NÃO duplica dados.
/// As datas são relativas a "hoje", para o relatório sempre ter números atuais.
/// </summary>
public static class DadosIniciais
{
    public const string LoginPadrao = "admin";
    public const string SenhaPadrao = "Admin@123";

    public static void Popular(AppDbContext db, ISenhaService senhaService)
    {
        if (!db.Usuarios.Any())
        {
            db.Usuarios.Add(new Usuario
            {
                Login = LoginPadrao,
                Nome = "Bibliotecário",
                SenhaHash = senhaService.GerarHash(SenhaPadrao)
            });
            db.SaveChanges();
        }

        if (db.Alunos.Any() || db.Livros.Any()) return;

        var hoje = DateTime.Today;
        var fimDoSemestre = hoje.AddMonths(6);

        var ana = new Aluno { Nome = "Ana Souza", Cpf = "52998224725", Ra = "20250101", ValidadeCarteirinha = fimDoSemestre, Email = "ana.souza@aluno.edu.br" };
        var bruno = new Aluno { Nome = "Bruno Martins", Cpf = "11144477735", Ra = "20250102", ValidadeCarteirinha = fimDoSemestre, Email = "bruno.martins@aluno.edu.br" };
        var carla = new Aluno { Nome = "Carla Nogueira", Cpf = "93541134780", Ra = "20240215", ValidadeCarteirinha = fimDoSemestre };
        var diego = new Aluno { Nome = "Diego Ferreira", Cpf = "39053344705", Ra = "20240318", ValidadeCarteirinha = fimDoSemestre, Email = "diego.ferreira@aluno.edu.br" };

        var engSoft = new Livro { Isbn = "9788575220016", Titulo = "Engenharia de Software Moderna", Autor = "Equipe de Ensino ADS", QuantidadeExemplares = 3 };
        var algoritmos = new Livro { Isbn = "9788535200027", Titulo = "Algoritmos e Estruturas de Dados", Autor = "Departamento de Computação", QuantidadeExemplares = 2 };
        var bancoDados = new Livro { Isbn = "9788565740036", Titulo = "Banco de Dados na Prática", Autor = "Núcleo de Sistemas de Informação", QuantidadeExemplares = 4 };
        var redes = new Livro { Isbn = "9788521610045", Titulo = "Redes de Computadores", Autor = "Laboratório de Redes", QuantidadeExemplares = 2 };
        var webDev = new Livro { Isbn = "9788576080053", Titulo = "Desenvolvimento Web com Angular", Autor = "Grupo de Front-end", QuantidadeExemplares = 3 };

        db.Alunos.AddRange(ana, bruno, carla, diego);
        db.Livros.AddRange(engSoft, algoritmos, bancoDados, redes, webDev);

        // (dias atrás do empréstimo, prazo em dias, devolvido após X dias ou null = ainda em aberto)
        Emprestimo Novo(Aluno aluno, Livro livro, int haDias, int prazo, int? devolvidoEm, string? obs = null) => new()
        {
            Aluno = aluno,
            Livro = livro,
            DataEmprestimo = hoje.AddDays(-haDias),
            DataPrevistaDevolucao = hoje.AddDays(-haDias + prazo),
            DataDevolucao = devolvidoEm is null ? null : hoje.AddDays(-haDias + devolvidoEm.Value),
            Observacao = obs
        };

        db.Emprestimos.AddRange(
            // Devolvidos
            Novo(ana, engSoft, 40, 14, 10),
            Novo(ana, bancoDados, 35, 7, 7),
            Novo(bruno, algoritmos, 38, 14, 18, "Devolveu com 4 dias de atraso"),
            Novo(bruno, engSoft, 30, 7, 6),
            Novo(carla, redes, 33, 7, 12, "Devolveu com 5 dias de atraso"),
            Novo(carla, webDev, 28, 14, 14),
            Novo(diego, bancoDados, 26, 7, 5),
            Novo(diego, algoritmos, 22, 7, 9, "Devolveu com 2 dias de atraso"),
            Novo(ana, webDev, 20, 14, 13),
            Novo(bruno, bancoDados, 18, 7, 7),
            // Em aberto
            Novo(carla, engSoft, 12, 7, null),   // atrasado
            Novo(ana, algoritmos, 5, 14, null),  // no prazo
            Novo(diego, webDev, 3, 7, null),     // no prazo
            Novo(bruno, redes, 1, 14, null));    // no prazo

        db.SaveChanges();
    }
}
