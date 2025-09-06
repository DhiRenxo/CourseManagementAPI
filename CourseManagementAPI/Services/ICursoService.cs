using CourseManagementAPI.DTOs;

namespace CourseManagementAPI.Services
{
    public interface ICursoService
    {
        Task<IEnumerable<CursoDto>> GetAllAsync();
        Task<CursoDto?> GetByIdAsync(int id);
        Task<CursoDto> CreateAsync(CursoCreateDto cursoDto);
        Task<bool> UpdateAsync(int id, CursoUpdateDto cursoDto);
        Task<bool> DeleteAsync(int id);
    }
}
