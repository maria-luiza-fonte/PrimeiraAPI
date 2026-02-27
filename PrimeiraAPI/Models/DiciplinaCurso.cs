namespace PrimeiraAPI.Models
{
    public class DiciplinaCurso
    {
        public Guid DiciplinaCursoId { get; set; }
        public Guid DiciplinaId { get; set; }
        public Guid CursoId { get; set; }
        public Diciplina? Diciplina { get; set; }
        public Curso? Curso { get; set; }
    }
}
