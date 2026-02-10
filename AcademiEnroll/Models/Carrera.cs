using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace AcademiEnroll.Models
{
    public class Carrera
    {
        [Key]
        public int IdCarrera { get; set; }

        [Required(ErrorMessage = "El nombre de la carrera es obligatorio")]
        [Display(Name = "Nombre de la Carrera")]
        public string Nombre { get; set; }

        [Display(Name = "Código")]
        public string Codigo { get; set; }

        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Display(Name = "Facultad")]
        public int? IdFacultad { get; set; }
        
        public virtual Facultad? Facultad { get; set; }
    }
}
