using CrudApi_2026.Entitis;    
using Microsoft.EntityFrameworkCore;

namespace CrudApi_2026.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base (options)
        {
            
        }
        public DbSet <Empleado> Empleados{ get; set; }

        public DbSet <Perfil> Perfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Perfil>(tb => {
                tb.HasKey(col => col.idPerfil);
                tb.Property(col=>col.idPerfil).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.Nombre).HasMaxLength(50);
                tb.HasData(
                    new Perfil { idPerfil = 1, Nombre = "Programador Back0" },
                    new Perfil { idPerfil = 2, Nombre = "Programador Senior" },
                    new Perfil { idPerfil = 3, Nombre = "Analista" }
                );
                tb.ToTable("Perfil");
            });

            modelBuilder.Entity<Empleado>(tb => {
                tb.HasKey(col => col.IdEmpleado);
                tb.Property(col => col.IdEmpleado).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.NombreCompleto).HasMaxLength(50);
                // Define la relación entre Empleado y Perfil
                tb.HasOne(col => col.PerfilReferencia).WithMany(p => p.EmpleadosReferencia).HasForeignKey(col => col.IdPerfil);
                tb.ToTable("Empleado");
            });

        }
    }
}
