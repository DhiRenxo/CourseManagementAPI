namespace CourseManagementAPI.DTOs
{
    public class CursoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }

    public class CursoCreateDto
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }

    public class CursoUpdateDto
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}
