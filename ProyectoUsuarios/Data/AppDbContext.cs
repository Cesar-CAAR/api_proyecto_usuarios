using System;
using Microsoft.EntityFrameworkCore;
using ProyectoUsuarios.Models;

namespace ProyectoUsuarios.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Mapeos explícitos opcionales para asegurar nombres limpios en Postgres
        modelBuilder.Entity<Usuario>().ToTable("usuarios");
        modelBuilder.Entity<Cliente>().ToTable("clientes");
    }
}