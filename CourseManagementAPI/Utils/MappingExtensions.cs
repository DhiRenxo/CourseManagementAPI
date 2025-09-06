using CourseManagementAPI.Models;
using CourseManagementAPI.DTOs;

namespace CourseManagementAPI.Utils
{
    public static class MappingExtensions
    {
        // ================== CURSO ==================
        public static CursoDto ToDto(this Curso model)
            => new CursoDto { Id = model.Id, Nombre = model.Nombre, Descripcion = model.Descripcion };

        public static Curso ToModel(this CursoCreateDto dto)
            => new Curso { Nombre = dto.Nombre, Descripcion = dto.Descripcion };

        public static void UpdateModel(this Curso model, CursoUpdateDto dto)
        {
            model.Nombre = dto.Nombre;
            model.Descripcion = dto.Descripcion;
        }

        // ================== ESTUDIANTE ==================
        public static EstudianteDto ToDto(this Estudiante model)
            => new EstudianteDto
            {
                Id = model.Id,
                NombreCompleto = model.NombreCompleto,
                Correo = model.Correo,
                Edad = model.Edad
            };

        public static Estudiante ToModel(this EstudianteCreateDto dto)
            => new Estudiante
            {
                NombreCompleto = dto.NombreCompleto,
                Correo = dto.Correo,
                Edad = dto.Edad
            };

        public static void UpdateModel(this Estudiante model, EstudianteUpdateDto dto)
        {
            model.NombreCompleto = dto.NombreCompleto;
            model.Correo = dto.Correo;
            model.Edad = dto.Edad;
        }

        public static InscripcionDto ToDto(this Inscripcion model)
        {
            return new InscripcionDto
            {
                Id = model.Id,
                CursoId = model.CursoId,
                CursoNombre = model.Curso?.Nombre ?? string.Empty,
                EstudianteId = model.EstudianteId,
                EstudianteNombre = model.Estudiante?.NombreCompleto ?? string.Empty,
                FechaInscripcion = model.FechaInscripcion
            };
        }

        public static Inscripcion ToModel(this InscripcionCreateDto dto)
        {
            return new Inscripcion
            {
                CursoId = dto.CursoId,
                EstudianteId = dto.EstudianteId,
                FechaInscripcion = DateTime.UtcNow
            };
        }

        public static void UpdateModel(this Inscripcion model, InscripcionUpdateDto dto)
        {
            model.CursoId = dto.CursoId;
            model.EstudianteId = dto.EstudianteId;
            // FechaInscripcion normalmente no se actualiza
        }

        public static UsuarioDto ToDto(this Usuario usuario)
        {
            return new UsuarioDto
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Rol = usuario.Rol,
                Correo = usuario.Correo
            };
        }
    }
}
