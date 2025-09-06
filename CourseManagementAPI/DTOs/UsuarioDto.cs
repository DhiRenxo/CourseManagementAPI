namespace CourseManagementAPI.DTOs
{
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Rol { get; set; }
        public string Correo { get; set; }
        public string Token { get; set; }
    }

    public class UsuarioCreateDto
    {
        public string Username { get; set; }
        public string Password { get; set; } 
        public string Rol { get; set; }
        public string Correo { get; set; }
    }

    public class UsuarioUpdateDto
    {
        public string Username { get; set; }
        public string Rol { get; set; }
        public string Correo { get; set; }
    }

    public class UsuarioLoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
