using CourseManagementAPI.DTOs;
using CourseManagementAPI.Models;
using CourseManagementAPI.Repositories;
using CourseManagementAPI.Services.Interfaces;
using CourseManagementAPI.Utils;

namespace CourseManagementAPI.Services
{
    public class InscripcionService : IInscripcionService
    {
        private readonly IInscripcionRepository _repository;

        public InscripcionService(IInscripcionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<InscripcionDto>> GetAllAsync()
        {
            var inscripciones = await _repository.GetAllAsync();
            return inscripciones.Select(i => i.ToDto()).ToList();
        }

        public async Task<InscripcionDto?> GetByIdAsync(int id)
        {
            var inscripcion = await _repository.GetByIdAsync(id);
            return inscripcion?.ToDto();
        }

        public async Task<IEnumerable<InscripcionDto>> GetByCursoIdAsync(int cursoId)
        {
            var inscripciones = await _repository.GetByCursoIdAsync(cursoId);
            return inscripciones.Select(i => i.ToDto()).ToList();
        }

        public async Task<IEnumerable<InscripcionDto>> GetByEstudianteIdAsync(int estudianteId)
        {
            var inscripciones = await _repository.GetByEstudianteIdAsync(estudianteId);
            return inscripciones.Select(i => i.ToDto()).ToList();
        }

        public async Task<InscripcionDto> CreateAsync(InscripcionCreateDto dto)
        {
            var model = dto.ToModel();
            await _repository.AddAsync(model);
            await _repository.SaveChangesAsync();
            return model.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, InscripcionUpdateDto dto)
        {
            var model = await _repository.GetByIdAsync(id);
            if (model == null) return false;

            model.CursoId = dto.CursoId;
            model.EstudianteId = dto.EstudianteId;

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
