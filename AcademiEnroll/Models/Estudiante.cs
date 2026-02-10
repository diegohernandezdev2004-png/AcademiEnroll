using System.ComponentModel.DataAnnotations;

namespace AcademiEnroll.Models
{
    public class Estudiante
    {
        [Key]
        public int IdEstudiante { get; set; }
        public string Nombre { get; set; }       
        public string Correo { get; set; }
        public int IdUsuario { get; set; }
        
        public int? IdCarrera { get; set; } // Nullable initially to avoid breaking existing users immediately, or we can make it required if we provide a default
        public virtual Carrera? Carrera { get; set; }
    }

}
