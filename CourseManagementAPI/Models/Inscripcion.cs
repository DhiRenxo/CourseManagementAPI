using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseManagementAPI.Models
{
    public class Inscripcion
    {
        public int Id { get; set; }

        [Required]
        public int CursoId { get; set; }

        [Required]
        public int EstudianteId { get; set; }

        public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;

        [ForeignKey("CursoId")]
        public Curso Curso { get; set; }

        [ForeignKey("EstudianteId")]
        public Estudiante Estudiante { get; set; }
    }
}
