using CourseManagementAPI.Models;
using CourseManagementAPI.Repositories;

namespace CourseManagementAPI.Repositories
{
    public interface IEstudianteRepository : IGenericRepository<Estudiante>
    {
        Task<Estudiante?> GetByCorreoAsync(string correo);
    }
}
