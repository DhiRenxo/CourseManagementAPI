using CourseManagementAPI.DTOs;
using CourseManagementAPI.Services;
using CourseManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class CursoController : ControllerBase
    {
        private readonly ICursoService _service;

        public CursoController(ICursoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CursoDto>>> GetAll()
        {
            var cursos = await _service.GetAllAsync();
            return Ok(cursos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CursoDto>> GetById(int id)
        {
            var curso = await _service.GetByIdAsync(id);
            if (curso == null)
                return NotFound(new { message = $"Curso con ID {id} no encontrado." });

            return Ok(curso);
        }

        [HttpPost]
        public async Task<ActionResult<CursoDto>> Create(CursoCreateDto cursoDto)
        {
            var curso = await _service.CreateAsync(cursoDto);
            return CreatedAtAction(nameof(GetById), new { id = curso.Id }, curso);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CursoUpdateDto cursoDto)
        {
            var updated = await _service.UpdateAsync(id, cursoDto);
            if (!updated)
                return NotFound(new { message = $"Curso con ID {id} no encontrado." });

            return NoContent();
        }

        [HttpDelete("{id}")]
        
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Curso con ID {id} no encontrado." });

            return NoContent();
        }
    }
}
