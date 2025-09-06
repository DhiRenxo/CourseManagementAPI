using CourseManagementAPI.Data;
using CourseManagementAPI.Models;
using CourseManagementAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CourseManagementAPI.Repositories
{
    public class InscripcionRepository : GenericRepository<Inscripcion>, IInscripcionRepository
    {
        private readonly ApplicationDbContext _context;

        public InscripcionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Inscripcion>> GetByCursoIdAsync(int cursoId)
        {
            return await _context.Inscripciones
                .Include(i => i.Curso)
                .Include(i => i.Estudiante)
                .Where(i => i.CursoId == cursoId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscripcion>> GetByEstudianteIdAsync(int estudianteId)
        {
            return await _context.Inscripciones
                .Include(i => i.Curso)
                .Include(i => i.Estudiante)
                .Where(i => i.EstudianteId == estudianteId)
                .ToListAsync();
        }
    }
}
