using CourseManagementAPI.Models;

namespace CourseManagementAPI.Repositories
{
    public interface IUsuarioRepository : IGenericRepository<Usuario>
    {
        Task<Usuario?> GetByUsernameAsync(string username);
        Task<Usuario?> GetByCorreoAsync(string correo);
    }
}
