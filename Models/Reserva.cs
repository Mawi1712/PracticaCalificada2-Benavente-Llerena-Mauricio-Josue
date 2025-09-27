using System.ComponentModel.DataAnnotations;

namespace PortalInmobiliario.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        public int InmuebleId { get; set; }
        public Inmueble? Inmueble { get; set; }

        public string UsuarioId { get; set; } = null!;
        public ApplicationUser? Usuario { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public DateTime FechaExpiracion { get; set; }
    }
}
