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
    public class InscripcionController : ControllerBase
    {
        private readonly IInscripcionService _service;

        public InscripcionController(IInscripcionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InscripcionDto>>> GetAll()
        {
            var inscripciones = await _service.GetAllAsync();
            return Ok(inscripciones);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InscripcionDto>> GetById(int id)
        {
            var inscripcion = await _service.GetByIdAsync(id);
            if (inscripcion == null)
                return NotFound(new { message = $"Inscripción con ID {id} no encontrada." });

            return Ok(inscripcion);
        }

        [HttpGet("curso/{cursoId}")]
        public async Task<ActionResult<IEnumerable<InscripcionDto>>> GetByCursoId(int cursoId)
        {
            var inscripciones = await _service.GetByCursoIdAsync(cursoId);
            return Ok(inscripciones);
        }

        [HttpGet("estudiante/{estudianteId}")]
        public async Task<ActionResult<IEnumerable<InscripcionDto>>> GetByEstudianteId(int estudianteId)
        {
            var inscripciones = await _service.GetByEstudianteIdAsync(estudianteId);
            return Ok(inscripciones);
        }

        [HttpPost]
        public async Task<ActionResult<InscripcionDto>> Create(InscripcionCreateDto dto)
        {
            var inscripcion = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = inscripcion.Id }, inscripcion);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InscripcionDto>> Update(int id, InscripcionUpdateDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated)
                return NotFound(new { message = $"Inscripción con ID {id} no encontrada." });

            var inscripcionActualizada = await _service.GetByIdAsync(id);
            return Ok(inscripcionActualizada); 
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Inscripción con ID {id} no encontrada." });

            return NoContent();
        }
    }
}
