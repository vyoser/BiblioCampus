using Microsoft.EntityFrameworkCore;
using BiblioCampusApi.Modelos;

namespace BiblioCampusApi.Dados;

/// <summary>
/// R5: DbContext do EF Core (Code First). Cada DbSet vira uma tabela no SQLite.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Livro> Livros => Set<Livro>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(e =>
        {
            e.Property(u => u.Login).HasMaxLength(50).IsRequired();
            e.Property(u => u.Nome).HasMaxLength(100).IsRequired();
            e.Property(u => u.SenhaHash).HasMaxLength(200).IsRequired();
            e.HasIndex(u => u.Login).IsUnique();
        });

        modelBuilder.Entity<Aluno>(e =>
        {
            e.Property(a => a.Nome).HasMaxLength(100).IsRequired();
            e.Property(a => a.Cpf).HasMaxLength(11).IsRequired();
            e.Property(a => a.Ra).HasMaxLength(8).IsRequired();
            e.Property(a => a.Email).HasMaxLength(100);
            e.HasIndex(a => a.Cpf).IsUnique();
            e.HasIndex(a => a.Ra).IsUnique();
        });

        modelBuilder.Entity<Livro>(e =>
        {
            e.Property(l => l.Isbn).HasMaxLength(13).IsRequired();
            e.Property(l => l.Titulo).HasMaxLength(150).IsRequired();
            e.Property(l => l.Autor).HasMaxLength(100).IsRequired();
            e.HasIndex(l => l.Isbn).IsUnique();
        });

        modelBuilder.Entity<Emprestimo>(e =>
        {
            e.Property(x => x.Observacao).HasMaxLength(500);

            // Relacionamentos 1:N. Restrict = o banco NÃO apaga empréstimos em cascata
            // quando alguém tenta excluir um aluno/livro que ainda tem histórico.
            e.HasOne(x => x.Aluno)
                .WithMany(a => a.Emprestimos)
                .HasForeignKey(x => x.AlunoId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Livro)
                .WithMany(l => l.Emprestimos)
                .HasForeignKey(x => x.LivroId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
