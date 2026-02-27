using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace PrimeiraAPI.Models
{
    public class Diciplina
    {
        public Guid DiciplinaId { get; set; }
        [Required]
        public string? Nome { get; set; }
        public int CargaHoraria { get; set; }

        public int Semestres { get; set; }

        public ICollection<Curso> Cursos { get; set; } = new List<Curso>();
    }
}
