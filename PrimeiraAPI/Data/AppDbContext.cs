using Microsoft.EntityFrameworkCore;

namespace PrimeiraAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        // DbSet => Representa uma coleção de entidades do tipo especificado, permitindo realizar operações de consulta e manipulação de dados.
        public DbSet<Models.Aluno> Alunos { get; set; }

    }
}
