using AcademiEnroll.Models;
using System.ComponentModel.DataAnnotations;

namespace AcademiEnroll.Models
{
    public class Materia
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nombre de Materia")]
        public string Nombre { get; set; }

        [Required]
        [Display(Name = "Codigo Materia")]
        public string Codigo { get; set; }

        [Required]
        [Display(Name = "Docente de Materia")]
        public int IdDocente { get; set; }

        [Display(Name = "Aula")]
        public string? Aula { get; set; }

        [Display(Name = "Día de la Semana")]
        public string? DiaSemana { get; set; }

        [Display(Name = "Hora de Inicio")]
        public string? HoraInicio { get; set; }

        [Display(Name = "Hora de Fin")]
        public string? HoraFin { get; set; }

        [Display(Name = "Cupo Máximo")]
        public int CupoMaximo { get; set; } = 30; // Valor por defecto

        public Docente? Docente { get; set; }
    }
}
