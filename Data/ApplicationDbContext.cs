using Microsoft.EntityFrameworkCore;
using EC.Models;

namespace EC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Evidencia> Evidencias { get; set; }
        public DbSet<Mensaje> Mensajes { get; set; }

        public DbSet<Estudiantes> Estudiantes { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<Calificacion> Calificaciones { get; set; }
        public DbSet<Logro> Logros { get; set; }
        public DbSet<Estudiante> Estudiantes333{ get; set; }
        public DbSet<Observacion> Observaciones { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Docente> Docentes { get; set; }
        public DbSet<Acudiente> Acudientes { get; set; }
        public DbSet<Rector> Rectores { get; set; }
        public DbSet<PasswordReset> PasswordResets { get; set; }
        public DbSet<Rol> Roles { get; set; } // relación con Usuarios

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Evidencia>()
    .Property(e => e.Nota)
    .HasPrecision(18, 2);

            modelBuilder.Entity<Asistencia>()
     .HasOne(a => a.Estudiantes)
     .WithMany()
     .HasForeignKey(a => a.IdEstudiante)
     .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Evidencia>()
    .HasOne(e => e.Estudiantes)
    .WithMany()
    .HasForeignKey(e => e.IdEstudiante)
    .OnDelete(DeleteBehavior.Cascade);


        }
    }
}