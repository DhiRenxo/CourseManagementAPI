using System;

namespace CourseManagementAPI.DTOs
{
    public class InscripcionDto
    {
        public int Id { get; set; }
        public int CursoId { get; set; }
        public string CursoNombre { get; set; }
        public int EstudianteId { get; set; }
        public string EstudianteNombre { get; set; }
        public DateTime FechaInscripcion { get; set; }
    }

    public class InscripcionCreateDto
    {
        public int CursoId { get; set; }
        public int EstudianteId { get; set; }
    }

    public class InscripcionUpdateDto
    {
        public int CursoId { get; set; }
        public int EstudianteId { get; set; }
    }
}
