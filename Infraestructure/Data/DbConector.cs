using PracticaDDD.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace PracticaDDD.Infrastructure.Data;

public class DbConector : DbContext
{
    public DbConector(DbContextOptions<DbConector> options)
        : base(options) {}

    public DbSet<Empleado> Empleados { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.ToTable("empleado", "referential");

            entity.HasKey(e => e.CodEmpleado);

            entity.Property(e => e.CodEmpleado).HasColumnName("codempleado");
            entity.Property(e => e.NumDoc).HasColumnName("numdoc");
            entity.Property(e => e.Nombre_Emp).HasColumnName("nombre_emp");
            entity.Property(e => e.Apellido_Emp).HasColumnName("apellido_emp");
        });
    }
}
