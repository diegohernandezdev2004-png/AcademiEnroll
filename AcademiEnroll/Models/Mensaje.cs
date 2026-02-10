using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademiEnroll.Models
{
    public class Mensaje
    {
        [Key]
        public int IdMensaje { get; set; }

        public int IdRemitente { get; set; }
        
        public int IdDestinatario { get; set; }
        
        [Required]
        public string Asunto { get; set; }
        
        [Required]
        public string Contenido { get; set; }
        
        public DateTime FechaEnvio { get; set; } = DateTime.Now;
        
        public bool Leido { get; set; } = false;

        [NotMapped]
        public string NombreRemitente { get; set; }
        
        [NotMapped]
        public string NombreDestinatario { get; set; }
    }
}
