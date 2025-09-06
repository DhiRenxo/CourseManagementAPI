using CourseManagementAPI.DTOs;
using CourseManagementAPI.Models;
using CourseManagementAPI.Repositories;
using CourseManagementAPI.Services.Interfaces;
using CourseManagementAPI.Utils;

namespace CourseManagementAPI.Services
{
    public class EstudianteService : IEstudianteService
    {
        private readonly IEstudianteRepository _repository;

        public EstudianteService(IEstudianteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<EstudianteDto>> GetAllAsync()
        {
            var estudiantes = await _repository.GetAllAsync();
            return estudiantes.Select(e => e.ToDto()).ToList();
        }

        public async Task<EstudianteDto?> GetByIdAsync(int id)
        {
            var estudiante = await _repository.GetByIdAsync(id);
            return estudiante?.ToDto();
        }

        public async Task<EstudianteDto> CreateAsync(EstudianteCreateDto dto)
        {
            var model = dto.ToModel();
            await _repository.AddAsync(model);
            await _repository.SaveChangesAsync();
            return model.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, EstudianteUpdateDto dto)
        {
            var model = await _repository.GetByIdAsync(id);
            if (model == null) return false;

            model.UpdateModel(dto);
            await _repository.UpdateAsync(model);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var model = await _repository.GetByIdAsync(id);
            if (model == null) return false;

            await _repository.DeleteAsync(model);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}
