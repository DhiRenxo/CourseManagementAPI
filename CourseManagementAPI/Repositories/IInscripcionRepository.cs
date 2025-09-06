using CourseManagementAPI.Models;

namespace CourseManagementAPI.Repositories
{
    public interface IInscripcionRepository : IGenericRepository<Inscripcion>
    {
        Task<IEnumerable<Inscripcion>> GetByCursoIdAsync(int cursoId);
        Task<IEnumerable<Inscripcion>> GetByEstudianteIdAsync(int estudianteId);
    }
}
