using CourseManagementAPI.DTOs;
using CourseManagementAPI.Models;
using CourseManagementAPI.Repositories;
using CourseManagementAPI.Utils;

namespace CourseManagementAPI.Services
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _repository;

        public CursoService(ICursoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CursoDto>> GetAllAsync()
        {
            var cursos = await _repository.GetAllAsync();
            return cursos.Select(c => c.ToDto()).ToList();
        }

        public async Task<CursoDto?> GetByIdAsync(int id)
        {
            var curso = await _repository.GetByIdAsync(id);
            return curso?.ToDto();
        }

        public async Task<CursoDto> CreateAsync(CursoCreateDto cursoDto)
        {
            var curso = cursoDto.ToModel();
            await _repository.AddAsync(curso);
            return curso.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, CursoUpdateDto cursoDto)
        {
            var curso = await _repository.GetByIdAsync(id);
            if (curso == null) return false;

            curso.UpdateModel(cursoDto);
            await _repository.UpdateAsync(curso);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var curso = await _repository.GetByIdAsync(id);
            if (curso == null) return false;

            await _repository.DeleteAsync(curso);
            return true;
        }
    }
}
