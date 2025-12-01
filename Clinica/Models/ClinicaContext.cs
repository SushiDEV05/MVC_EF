using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Clinica.Models;

public partial class ClinicaContext : DbContext
{
    public ClinicaContext()
    {
    }

    public ClinicaContext(DbContextOptions<ClinicaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Atencione> Atenciones { get; set; }

    public virtual DbSet<Cita> Citas { get; set; }

    public virtual DbSet<HistorialesClinico> HistorialesClinicos { get; set; }

    public virtual DbSet<Paciente> Pacientes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server=SUSHIPC;database=Clinica;Trusted_Connection=True; TrustServerCertificate=True; \nEncrypt=false;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Atencione>(entity =>
        {
            entity.HasKey(e => e.AtencionId).HasName("PK__Atencion__E8E5CA4269D6AC80");

            entity.Property(e => e.AtencionId).HasColumnName("AtencionID");
            entity.Property(e => e.CitaId).HasColumnName("CitaID");
            entity.Property(e => e.Diagnostico).HasMaxLength(500);
            entity.Property(e => e.FechaAtencion).HasColumnType("datetime");
            entity.Property(e => e.HistorialId).HasColumnName("HistorialID");
            entity.Property(e => e.MotivoConsulta).HasMaxLength(500);
            entity.Property(e => e.Tratamiento).HasMaxLength(1000);

            entity.HasOne(d => d.Cita).WithMany(p => p.Atenciones)
                .HasForeignKey(d => d.CitaId)
                .HasConstraintName("FK__Atencione__CitaI__412EB0B6");

            entity.HasOne(d => d.Historial).WithMany(p => p.Atenciones)
                .HasForeignKey(d => d.HistorialId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Atencione__Histo__403A8C7D");
        });

        modelBuilder.Entity<Cita>(entity =>
        {
            entity.HasKey(e => e.CitaId).HasName("PK__Citas__F0E2D9F250CAA349");

            entity.Property(e => e.CitaId).HasColumnName("CitaID");
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.FechaHora).HasColumnType("datetime");
            entity.Property(e => e.Motivo).HasMaxLength(255);
            entity.Property(e => e.PacienteId).HasColumnName("PacienteID");

            entity.HasOne(d => d.Paciente).WithMany(p => p.Cita)
                .HasForeignKey(d => d.PacienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Citas__PacienteI__398D8EEE");
        });

        modelBuilder.Entity<HistorialesClinico>(entity =>
        {
            entity.HasKey(e => e.HistorialId).HasName("PK__Historia__975206EF411DF016");

            entity.HasIndex(e => e.PacienteId, "UQ__Historia__9353C07E600245DA").IsUnique();

            entity.Property(e => e.HistorialId).HasColumnName("HistorialID");
            entity.Property(e => e.Alergias).HasMaxLength(500);
            entity.Property(e => e.AntecedentesFamiliares).HasMaxLength(500);
            entity.Property(e => e.PacienteId).HasColumnName("PacienteID");

            entity.HasOne(d => d.Paciente).WithOne(p => p.HistorialesClinico)
                .HasForeignKey<HistorialesClinico>(d => d.PacienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Historial__Pacie__3D5E1FD2");
        });

        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.HasKey(e => e.PacienteId).HasName("PK__Paciente__9353C07F028D0DC9");

            entity.Property(e => e.PacienteId).HasColumnName("PacienteID");
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Genero)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(15);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
