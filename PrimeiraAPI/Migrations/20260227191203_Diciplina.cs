using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeiraAPI.Migrations
{
    /// <inheritdoc />
    public partial class Diciplina : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AlunosCursos_Alunos_AlunoId",
                table: "AlunosCursos");

            migrationBuilder.DropColumn(
                name: "AluboId",
                table: "AlunosCursos");

            migrationBuilder.AlterColumn<Guid>(
                name: "AlunoId",
                table: "AlunosCursos",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "Diciplinas",
                columns: table => new
                {
                    DiciplinaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CargaHoraria = table.Column<int>(type: "int", nullable: false),
                    Semestres = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diciplinas", x => x.DiciplinaId);
                });

            migrationBuilder.CreateTable(
                name: "CursoDiciplina",
                columns: table => new
                {
                    CursosCursoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiciplinasDiciplinaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CursoDiciplina", x => new { x.CursosCursoId, x.DiciplinasDiciplinaId });
                    table.ForeignKey(
                        name: "FK_CursoDiciplina_Cursos_CursosCursoId",
                        column: x => x.CursosCursoId,
                        principalTable: "Cursos",
                        principalColumn: "CursoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CursoDiciplina_Diciplinas_DiciplinasDiciplinaId",
                        column: x => x.DiciplinasDiciplinaId,
                        principalTable: "Diciplinas",
                        principalColumn: "DiciplinaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DiciplinasCursos",
                columns: table => new
                {
                    DiciplinaCursoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiciplinaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CursoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiciplinasCursos", x => x.DiciplinaCursoId);
                    table.ForeignKey(
                        name: "FK_DiciplinasCursos_Cursos_CursoId",
                        column: x => x.CursoId,
                        principalTable: "Cursos",
                        principalColumn: "CursoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DiciplinasCursos_Diciplinas_DiciplinaId",
                        column: x => x.DiciplinaId,
                        principalTable: "Diciplinas",
                        principalColumn: "DiciplinaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CursoDiciplina_DiciplinasDiciplinaId",
                table: "CursoDiciplina",
                column: "DiciplinasDiciplinaId");

            migrationBuilder.CreateIndex(
                name: "IX_DiciplinasCursos_CursoId",
                table: "DiciplinasCursos",
                column: "CursoId");

            migrationBuilder.CreateIndex(
                name: "IX_DiciplinasCursos_DiciplinaId",
                table: "DiciplinasCursos",
                column: "DiciplinaId");

            migrationBuilder.AddForeignKey(
                name: "FK_AlunosCursos_Alunos_AlunoId",
                table: "AlunosCursos",
                column: "AlunoId",
                principalTable: "Alunos",
                principalColumn: "AlunoId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AlunosCursos_Alunos_AlunoId",
                table: "AlunosCursos");

            migrationBuilder.DropTable(
                name: "CursoDiciplina");

            migrationBuilder.DropTable(
                name: "DiciplinasCursos");

            migrationBuilder.DropTable(
                name: "Diciplinas");

            migrationBuilder.AlterColumn<Guid>(
                name: "AlunoId",
                table: "AlunosCursos",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "AluboId",
                table: "AlunosCursos",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddForeignKey(
                name: "FK_AlunosCursos_Alunos_AlunoId",
                table: "AlunosCursos",
                column: "AlunoId",
                principalTable: "Alunos",
                principalColumn: "AlunoId");
        }
    }
}
