using CourseManagementAPI.DTOs;

namespace CourseManagementAPI.Services.Interfaces
{
    public interface IEstudianteService
    {
        Task<IEnumerable<EstudianteDto>> GetAllAsync();
        Task<EstudianteDto?> GetByIdAsync(int id);
        Task<EstudianteDto> CreateAsync(EstudianteCreateDto dto);
        Task<bool> UpdateAsync(int id, EstudianteUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
