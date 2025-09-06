using CourseManagementAPI.Data;
using CourseManagementAPI.Models;
using CourseManagementAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CourseManagementAPI.Repositories
{
    public class EstudianteRepository : GenericRepository<Estudiante>, IEstudianteRepository
    {
        private readonly ApplicationDbContext _context;

        public EstudianteRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Estudiante?> GetByCorreoAsync(string correo)
        {
            return await _context.Estudiantes.FirstOrDefaultAsync(e => e.Correo == correo);
        }
    }
}
