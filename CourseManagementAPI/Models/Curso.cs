using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CourseManagementAPI.Models
{
    public class Curso
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; }

        [MaxLength(500)]
        public string Descripcion { get; set; }

        // Relación con Inscripciones
        public ICollection<Inscripcion> Inscripciones { get; set; }
    }
}
