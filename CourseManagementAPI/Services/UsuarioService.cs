using CourseManagementAPI.DTOs;
using CourseManagementAPI.Models;
using CourseManagementAPI.Services.Interfaces;
using CourseManagementAPI.Utils;
using BCrypt.Net;
using CourseManagementAPI.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace CourseManagementAPI.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        private readonly IConfiguration _configuration;


        public UsuarioService(IUsuarioRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
        {
            var usuarios = await _repository.GetAllAsync();
            return usuarios.Select(u => u.ToDto()).ToList();
        }

        public async Task<UsuarioDto?> GetByIdAsync(int id)
        {
            var usuario = await _repository.GetByIdAsync(id);
            return usuario?.ToDto();
        }

        public async Task<UsuarioDto?> GetByUsernameAsync(string username)
        {
            var usuario = await _repository.GetByUsernameAsync(username);
            return usuario?.ToDto();
        }

        public async Task<UsuarioDto> CreateAsync(UsuarioCreateDto dto)
        {
            var model = new Usuario
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // 👈 guardamos hash
                Rol = dto.Rol,
                Correo = dto.Correo
            };

            await _repository.AddAsync(model);
            await _repository.SaveChangesAsync();

            return model.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, UsuarioUpdateDto dto)
        {
            var usuario = await _repository.GetByIdAsync(id);
            if (usuario == null) return false;

            usuario.Username = dto.Username;
            usuario.Rol = dto.Rol;
            usuario.Correo = dto.Correo;

            await _repository.UpdateAsync(usuario);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var usuario = await _repository.GetByIdAsync(id);
            if (usuario == null) return false;

            await _repository.DeleteAsync(usuario);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<UsuarioDto?> LoginAsync(UsuarioLoginDto dto)
            {
                var usuario = await _repository.GetByUsernameAsync(dto.Username);
                if (usuario == null) return null;

                bool valid = BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash);
                if (!valid) return null;

                var usuarioDto = usuario.ToDto();
                var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);
                var issuer = _configuration["Jwt:Issuer"];
                var audience = _configuration["Jwt:Audience"];

                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                new Claim(ClaimTypes.Name, usuario.Id.ToString()),
                new Claim(ClaimTypes.Role, usuario.Rol)
            }),
                    Expires = DateTime.UtcNow.AddHours(1),
                    Issuer = issuer,
                    Audience = audience,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                usuarioDto.Token = tokenHandler.WriteToken(token);

                return usuarioDto;
            }

    }

}
