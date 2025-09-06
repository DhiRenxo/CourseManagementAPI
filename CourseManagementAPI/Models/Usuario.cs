using System.ComponentModel.DataAnnotations;

namespace CourseManagementAPI.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(20)]
        public string Rol { get; set; } 

        [EmailAddress]
        public string Correo { get; set; }
    }
}
