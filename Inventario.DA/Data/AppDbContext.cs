using Inventario.DA.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventario.DA.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Producto> Productos => Set<Producto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.Property(p => p.Precio).HasColumnType("decimal(18,2)");
        });
    }
}
