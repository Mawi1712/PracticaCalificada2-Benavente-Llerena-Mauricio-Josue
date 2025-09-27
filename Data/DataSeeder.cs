using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Models;

namespace PortalInmobiliario.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var db = services.GetRequiredService<ApplicationDbContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // Seed roles
            if (!await roleManager.RoleExistsAsync("Broker"))
                await roleManager.CreateAsync(new IdentityRole("Broker"));

            // Create default broker user
            var brokerEmail = "broker@demo.local";
            var broker = await userManager.FindByEmailAsync(brokerEmail);
            if (broker == null)
            {
                broker = new ApplicationUser { UserName = "broker", Email = brokerEmail, EmailConfirmed = true };
                await userManager.CreateAsync(broker, "P@ssw0rd!");
                await userManager.AddToRoleAsync(broker, "Broker");
            }

            // Seed inmuebles if none
            if (!await db.Inmuebles.AnyAsync())
            {
                db.Inmuebles.AddRange(
                    new Inmueble { Codigo = "DEP001", Titulo = "Departamento moderno 2D", Ciudad = "Lima", Tipo = TipoInmueble.Departamento, Dormitorios = 2, Banos = 1, MetrosCuadrados = 65, Precio = 1200, Imagen = "/images/depto1.jpg", Activo = true },
                    new Inmueble { Codigo = "CASA01", Titulo = "Casa amplia con jardín", Ciudad = "Arequipa", Tipo = TipoInmueble.Casa, Dormitorios = 4, Banos = 3, MetrosCuadrados = 220, Precio = 250000, Imagen = "/images/casa1.jpg", Activo = true },
                    new Inmueble { Codigo = "OFI01", Titulo = "Oficina céntrica", Ciudad = "Lima", Tipo = TipoInmueble.Oficina, Dormitorios = 0, Banos = 1, MetrosCuadrados = 45, Precio = 900, Imagen = "/images/oficina1.jpg", Activo = true }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}
