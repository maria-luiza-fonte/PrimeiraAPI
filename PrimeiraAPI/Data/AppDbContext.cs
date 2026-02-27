using Microsoft.EntityFrameworkCore;
using PrimeiraAPI.Models;

namespace PrimeiraAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        // DbSet => Representa uma coleção de entidades do tipo especificado, permitindo realizar operações de consulta e manipulação de dados.
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Curso > Cursos { get; set; }
        public DbSet<Diciplina> Diciplinas { get; set; }
        public DbSet<AlunoCurso> AlunosCursos { get; set; }
        public DbSet<DiciplinaCurso> DiciplinasCursos { get; set; }
    }
}
