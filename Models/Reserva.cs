using System.ComponentModel.DataAnnotations;

namespace PortalInmobiliario.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required]
        public int InmuebleId { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        public DateTime FechaExpiracion { get; set; } = DateTime.UtcNow.AddDays(1);
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public Inmueble? Inmueble { get; set; }
    }
}
