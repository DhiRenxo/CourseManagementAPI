using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CourseManagementAPI.Models
{
    public class Estudiante
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string NombreCompleto { get; set; }

        [Required]
        [EmailAddress]
        public string Correo { get; set; }

        public int Edad { get; set; }

        public ICollection<Inscripcion> Inscripciones { get; set; }
    }
}
