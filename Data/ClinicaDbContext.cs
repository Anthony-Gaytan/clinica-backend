using ClinicaBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaBackend.Data
{
      public class ClinicaDbContext : DbContext
      {
            public ClinicaDbContext(DbContextOptions<ClinicaDbContext> options)
                : base(options)
            {
            }

            public DbSet<Paciente> Pacientes => Set<Paciente>();
            public DbSet<Cita> Citas => Set<Cita>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                  base.OnModelCreating(modelBuilder);

                  // ============================
                  //   PACIENTE
                  // ============================
                  modelBuilder.Entity<Paciente>(entity =>
                  {
                        entity.ToTable("Pacientes");
                        entity.HasKey(p => p.Id);

                        entity.Property(p => p.Documento)
                        .IsRequired()
                        .HasMaxLength(20);

                        entity.Property(p => p.Nombres)
                        .IsRequired()
                        .HasMaxLength(100);

                        entity.Property(p => p.Apellidos)
                        .IsRequired()
                        .HasMaxLength(100);

                        entity.Property(p => p.Telefono)
                        .HasMaxLength(20);

                        entity.Property(p => p.Correo)
                        .HasMaxLength(100);

                        // Para login real
                        entity.Property(p => p.Password)
                        .IsRequired()
                        .HasMaxLength(100);

                        // Relación Paciente → Citas (1 a muchos)
                        entity.HasMany(p => p.Citas)
                        .WithOne(c => c.Paciente)
                        .HasForeignKey(c => c.PacienteId);
                  });

                  // ============================
                  //   CITA
                  // ============================
                  modelBuilder.Entity<Cita>(entity =>
                  {
                        entity.ToTable("Citas");
                        entity.HasKey(c => c.Id);

                        // Fecha y hora completa de la cita
                        entity.Property(c => c.FechaHora)
                        .IsRequired();

                        // Especialidad de la cita
                        entity.Property(c => c.Especialidad)
                        .IsRequired()
                        .HasMaxLength(100);

                        // Nombre del odontólogo
                        entity.Property(c => c.Odontologo)
                        .IsRequired()
                        .HasMaxLength(120);

                        entity.Property(c => c.Motivo)
                        .IsRequired()
                        .HasMaxLength(200);

                        entity.Property(c => c.Estado)
                        .IsRequired()
                        .HasMaxLength(20);

                        // Relación inversa (opcional, por claridad)
                        entity.HasOne(c => c.Paciente)
                        .WithMany(p => p.Citas)
                        .HasForeignKey(c => c.PacienteId);
                  });
            }
      }
}
