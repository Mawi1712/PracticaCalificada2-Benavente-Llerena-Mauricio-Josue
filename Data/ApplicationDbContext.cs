using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Models;

namespace PortalInmobiliario.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Inmueble> Inmuebles { get; set; } = null!;
        public DbSet<Visita> Visitas { get; set; } = null!;
        public DbSet<Reserva> Reservas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Inmueble>()
                .HasIndex(i => i.Codigo)
                .IsUnique();

            builder.Entity<Inmueble>()
                .ToTable(tb => tb.HasCheckConstraint("CK_Inmueble_Precio_Metros", "Precio > 0 AND MetrosCuadrados > 0"));

            builder.Entity<Visita>()
                .ToTable(tb => tb.HasCheckConstraint("CK_Visita_Fechas", "FechaInicio < FechaFin"));

            builder.Entity<Visita>().HasIndex(v => new { v.InmuebleId, v.FechaInicio, v.FechaFin });
            builder.Entity<Reserva>().HasIndex(r => new { r.InmuebleId, r.FechaExpiracion });

            builder.Entity<Visita>()
                .HasOne(v => v.Inmueble)
                .WithMany(i => i.Visitas)
                .HasForeignKey(v => v.InmuebleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Reserva>()
                .HasOne(r => r.Inmueble)
                .WithMany(i => i.Reservas)
                .HasForeignKey(r => r.InmuebleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Inmueble>().HasData(
                new Inmueble {
                    Id = 1,
                    Codigo = "A-101",
                    Titulo = "Depto céntrico 2D",
                    Tipo = TipoInmueble.Departamento,
                    Ciudad = "Lima",
                    Direccion = "Av. Principal 123",
                    Dormitorios = 2,
                    Banos = 1,
                    MetrosCuadrados = 55.5,
                    Precio = 85000M,
                    Activo = true,
                    Imagen = null
                },
                new Inmueble {
                    Id = 2,
                    Codigo = "C-201",
                    Titulo = "Casa familiar 3D",
                    Tipo = TipoInmueble.Casa,
                    Ciudad = "Arequipa",
                    Direccion = "Calle Falsa 742",
                    Dormitorios = 3,
                    Banos = 2,
                    MetrosCuadrados = 120.0,
                    Precio = 180000M,
                    Activo = true,
                    Imagen = null
                },
                new Inmueble {
                    Id = 3,
                    Codigo = "O-301",
                    Titulo = "Oficina pequeña",
                    Tipo = TipoInmueble.Oficina,
                    Ciudad = "Lima",
                    Direccion = "Jirón Negocios 10",
                    Dormitorios = 0,
                    Banos = 1,
                    MetrosCuadrados = 30.0,
                    Precio = 45000M,
                    Activo = true,
                    Imagen = null
                }
            );
        }
    }
}
