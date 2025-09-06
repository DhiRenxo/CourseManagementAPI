using CourseManagementAPI.DTOs;

namespace CourseManagementAPI.Services
{
    public interface IInscripcionService
    {
        Task<IEnumerable<InscripcionDto>> GetAllAsync();
        Task<InscripcionDto?> GetByIdAsync(int id);
        Task<IEnumerable<InscripcionDto>> GetByCursoIdAsync(int cursoId);
        Task<IEnumerable<InscripcionDto>> GetByEstudianteIdAsync(int estudianteId);
        Task<InscripcionDto> CreateAsync(InscripcionCreateDto dto);
        Task<bool> UpdateAsync(int id, InscripcionUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
