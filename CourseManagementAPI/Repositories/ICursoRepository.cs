using CourseManagementAPI.Models;

namespace CourseManagementAPI.Repositories
{
    public interface ICursoRepository
    {
        Task<IEnumerable<Curso>> GetAllAsync();
        Task<Curso?> GetByIdAsync(int id);
        Task AddAsync(Curso curso);
        Task UpdateAsync(Curso curso);
        Task DeleteAsync(Curso curso);
        Task<bool> ExistsAsync(int id);
    }
}
