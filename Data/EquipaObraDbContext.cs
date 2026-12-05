using System;
using System.Collections.Generic;
using EquipaObra.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipaObra.Data;

public partial class EquipaObraDbContext : DbContext
{
    public EquipaObraDbContext()
    {
    }

    public EquipaObraDbContext(DbContextOptions<EquipaObraDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alquiler> Alquileres { get; set; }

    public virtual DbSet<AlquilerDetalle> AlquilerDetalles { get; set; }

    public virtual DbSet<CategoriaEquipo> CategoriaEquipos { get; set; }

    public virtual DbSet<Equipo> Equipos { get; set; }

    public virtual DbSet<Marca> Marcas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alquiler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Alquiler__3214EC07EEBE8DBC");

            entity.ToTable("Alquiler");

            entity.Property(e => e.ClienteRuc)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DireccionObra)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Activo");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.GarantiaTotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Total).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<AlquilerDetalle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Alquiler__3214EC07DDE39FCE");

            entity.ToTable("AlquilerDetalle");

            entity.Property(e => e.Descuento).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TarifaDiaria).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdAlquilerNavigation).WithMany(p => p.AlquilerDetalles)
                .HasForeignKey(d => d.IdAlquiler)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AlquilerD__IdAlq__619B8048");

            entity.HasOne(d => d.IdEquipoNavigation).WithMany(p => p.AlquilerDetalles)
                .HasForeignKey(d => d.IdEquipo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AlquilerD__IdEqu__628FA481");
        });

        modelBuilder.Entity<CategoriaEquipo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC073026D841");

            entity.ToTable("CategoriaEquipo");

            entity.HasIndex(e => e.Nombre, "UQ__Categori__75E3EFCFB9F27021").IsUnique();

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Equipo__3214EC07F4D75430");

            entity.ToTable("Equipo");

            entity.HasIndex(e => e.Codigo, "UQ__Equipo__06370DAC05A46279").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ__Equipo__75E3EFCF00694E50").IsUnique();

            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("ACTIVO");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Garantia).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TarifaDiaria).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Url)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Equipos)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Equipo__IdCatego__52593CB8");

            entity.HasOne(d => d.IdMarcaNavigation).WithMany(p => p.Equipos)
                .HasForeignKey(d => d.IdMarca)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Equipo__IdMarca__534D60F1");
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Marca__3214EC0741FEE8EF");

            entity.ToTable("Marca");

            entity.HasIndex(e => e.Nombre, "UQ__Marca__75E3EFCF716126AA").IsUnique();

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PaisOrigen)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
