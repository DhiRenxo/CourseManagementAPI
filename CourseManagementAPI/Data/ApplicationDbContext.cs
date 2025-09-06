using Microsoft.EntityFrameworkCore;
using CourseManagementAPI.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CourseManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tablas
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Curso
            modelBuilder.Entity<Curso>()
                .HasMany(c => c.Inscripciones)
                .WithOne(i => i.Curso)
                .HasForeignKey(i => i.CursoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de Estudiante
            modelBuilder.Entity<Estudiante>()
                .HasMany(e => e.Inscripciones)
                .WithOne(i => i.Estudiante)
                .HasForeignKey(i => i.EstudianteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de Inscripción (relación muchos a muchos)
            modelBuilder.Entity<Inscripcion>()
                .HasKey(i => i.Id);

            modelBuilder.Entity<Inscripcion>()
                .HasOne(i => i.Curso)
                .WithMany(c => c.Inscripciones)
                .HasForeignKey(i => i.CursoId);

            modelBuilder.Entity<Inscripcion>()
                .HasOne(i => i.Estudiante)
                .WithMany(e => e.Inscripciones)
                .HasForeignKey(i => i.EstudianteId);

            // Configuración de Usuario
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Username)
                .IsUnique();
        }
    }
}
