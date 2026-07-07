using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProductosMedicos.DAL.Entidades;

namespace ProductosMedicos.DAL.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // Intencionalmente vacío. El proveedor (SQLite) se configura por DI en Program.cs.
    {
        if (!optionsBuilder.IsConfigured)
        {
            // No-op: la cadena de conexión se inyecta desde la aplicación.
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categoria");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Descripcion).HasDefaultValue("Sin descripción");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Producto");
            entity.Property(e => e.Id).HasColumnName("ID");

            // Relación: un Producto pertenece a una Categoría (muchos a uno).
            entity.HasOne(d => d.FkcategoriaNavigation)
                  .WithMany(p => p.Productos)
                  .HasForeignKey(d => d.Fkcategoria);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}