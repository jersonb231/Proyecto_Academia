using Microsoft.EntityFrameworkCore;
using academia.Models;

namespace academia.Data
{
    public class AcademiaContext : DbContext
    {
        public AcademiaContext(DbContextOptions<AcademiaContext> options)
            : base(options) { }

        public DbSet<Estado> Estados { get; set; }
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<EstiloDanza> EstilosDanza { get; set; }
        public DbSet<Clase> Clases { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }
        public DbSet<Representante> Representantes { get; set; }
        public DbSet<Cobro> Cobros { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración para PostgreSQL - manejar fechas como UTC
            modelBuilder.Entity<Asistencia>()
                .Property(a => a.FechaAsis)
                .HasConversion(
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            modelBuilder.Entity<Estudiante>()
                .Property(e => e.FechaNacimientoAlu)
                .HasConversion(
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null,
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null);

            modelBuilder.Entity<Estudiante>()
                .Property(e => e.FechaCreacion)
                .HasConversion(
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            modelBuilder.Entity<Estudiante>()
                .Property(e => e.FechaActualizacion)
                .HasConversion(
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            modelBuilder.Entity<Clase>()
                .Property(c => c.FechaInicio)
                .HasConversion(
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null,
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null);

            modelBuilder.Entity<Clase>()
                .Property(c => c.FechaFin)
                .HasConversion(
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null,
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null);

            modelBuilder.Entity<Cobro>()
                .Property(c => c.FechaPago)
                .HasConversion(
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null,
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null);

            modelBuilder.Entity<Cobro>()
                .Property(c => c.FechaVencimiento)
                .HasConversion(
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null,
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null);

            modelBuilder.Entity<Cobro>()
                .Property(c => c.FechaCreacion)
                .HasConversion(
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            modelBuilder.Entity<Inscripcion>()
                .Property(i => i.FechaInsc)
                .HasConversion(
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            modelBuilder.Entity<Inscripcion>()
                .Property(i => i.FechaBaja)
                .HasConversion(
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null,
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null);

            modelBuilder.Entity<Persona>()
                .Property(p => p.FechaNacimiento)
                .HasConversion(
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null,
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : (DateTime?)null);

            modelBuilder.Entity<Persona>()
                .Property(p => p.FechaCreacion)
                .HasConversion(
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            modelBuilder.Entity<Persona>()
                .Property(p => p.FechaActualizacion)
                .HasConversion(
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            // Persona solo se relaciona con Profesor (usuarios del sistema)
            modelBuilder.Entity<Persona>()
                .HasMany(p => p.Profesores)
                .WithOne(pr => pr.Persona)
                .HasForeignKey(pr => pr.IdPersona)
                .OnDelete(DeleteBehavior.SetNull);

            // Estudiante tiene sus propios datos (no depende de Persona)
            modelBuilder.Entity<Estudiante>()
                .HasMany(e => e.Inscripciones)
                .WithOne(i => i.Estudiante)
                .HasForeignKey(i => i.IdAlumno)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Estudiante>()
                .HasMany(e => e.Cobros)
                .WithOne(c => c.Estudiante)
                .HasForeignKey(c => c.IdAlumno)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Estudiante>()
                .HasMany(e => e.Asistencias)
                .WithOne(a => a.Estudiante)
                .HasForeignKey(a => a.IdAlumno)
                .OnDelete(DeleteBehavior.Cascade);

            // Representante pertenece a un estudiante específico
            modelBuilder.Entity<Estudiante>()
                .HasMany(e => e.Representantes)
                .WithOne(r => r.Estudiante)
                .HasForeignKey(r => r.IdAlumno)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuraciones de Clase
            modelBuilder.Entity<Clase>()
                .HasMany(c => c.Inscripciones)
                .WithOne(i => i.Clase)
                .HasForeignKey(i => i.IdClase)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Clase>()
                .HasMany(c => c.Asistencias)
                .WithOne(a => a.Clase)
                .HasForeignKey(a => a.IdClase)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Profesor>()
                .HasMany(p => p.Clases)
                .WithOne(c => c.Profesor)
                .HasForeignKey(c => c.IdProfesor)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<EstiloDanza>()
                .HasMany(ed => ed.Clases)
                .WithOne(c => c.EstiloDanza)
                .HasForeignKey(c => c.IdEstilo)
                .OnDelete(DeleteBehavior.SetNull);

            // Índices únicos para mejorar rendimiento
            modelBuilder.Entity<Persona>()
                .HasIndex(p => p.Correo)
                .IsUnique();

            modelBuilder.Entity<Representante>()
                .HasIndex(r => r.Correo);
        }
    }
}
