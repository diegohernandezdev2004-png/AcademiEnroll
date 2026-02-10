using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace AcademiEnroll.Models
{
    public class Facultad
    {
        [Key]
        public int IdFacultad { get; set; }

        [Required(ErrorMessage = "El nombre de la facultad es obligatorio")]
        [Display(Name = "Nombre de la Facultad")]
        public string Nombre { get; set; }

        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }
}
