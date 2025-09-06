namespace CourseManagementAPI.DTOs
{
    public class EstudianteDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public int Edad { get; set; }
    }

    public class EstudianteCreateDto
    {
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public int Edad { get; set; }
    }

    public class EstudianteUpdateDto
    {
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public int Edad { get; set; }
    }
}
