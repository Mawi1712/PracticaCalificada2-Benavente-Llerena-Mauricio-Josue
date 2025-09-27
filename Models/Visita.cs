using System.ComponentModel.DataAnnotations;

namespace PortalInmobiliario.Models
{
    public enum EstadoVisita { Solicitada, Confirmada, Cancelada }

    public class Visita
    {
        public int Id { get; set; }

        public int InmuebleId { get; set; }
        public Inmueble? Inmueble { get; set; }

        public string UsuarioId { get; set; } = null!;
        public ApplicationUser? Usuario { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        public EstadoVisita Estado { get; set; } = EstadoVisita.Solicitada;

        public string? Notas { get; set; }
    }
}
