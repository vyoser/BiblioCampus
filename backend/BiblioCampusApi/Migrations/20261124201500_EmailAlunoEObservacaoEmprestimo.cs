using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiblioCampusApi.Migrations
{
    /// <summary>
    /// Migration 2 — evolução do modelo (Sprint 2):
    /// e-mail do aluno (aviso de devolução) e observação do empréstimo (estado do livro, motivo do atraso).
    /// As duas colunas são opcionais para não quebrar os registros que já existiam.
    /// </summary>
    public partial class EmailAlunoEObservacaoEmprestimo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Alunos",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observacao",
                table: "Emprestimos",
                type: "TEXT",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "Email", table: "Alunos");
            migrationBuilder.DropColumn(name: "Observacao", table: "Emprestimos");
        }
    }
}
