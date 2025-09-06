using CourseManagementAPI.DTOs;
using CourseManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CourseManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public AuthController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] UsuarioCreateDto dto)
        {
            var usuario = await _usuarioService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetProfile), new { id = usuario.Id }, new
            {
                message = "Registro exitoso",
                usuario
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] UsuarioLoginDto dto)
        {
            var usuario = await _usuarioService.LoginAsync(dto);
            if (usuario == null)
                return Unauthorized(new { message = "Usuario o contraseña incorrectos" });

            return Ok(new
            {
                message = "Login exitoso",
                usuario
            });
        }

        [HttpGet("profile/{id}")]
        public async Task<ActionResult> GetProfile(int id)
        {
            var usuario = await _usuarioService.GetByIdAsync(id);
            if (usuario == null)
                return NotFound(new { message = $"Usuario con ID {id} no encontrado." });

            return Ok(usuario);
        }
    }
}
