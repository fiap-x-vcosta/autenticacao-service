using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var usuarios = modelBuilder.Entity<Usuario>();
        usuarios.ToTable("usuarios");
        usuarios.HasKey(u => u.Id);
        usuarios.Property(u => u.Email).HasMaxLength(320).IsRequired();
        usuarios.HasIndex(u => u.Email).IsUnique();
        usuarios.Property(u => u.SenhaHash).IsRequired();
        usuarios.Property(u => u.Role).HasMaxLength(16).IsRequired();
        usuarios.Property(u => u.CriadoEm).IsRequired();
    }
}
