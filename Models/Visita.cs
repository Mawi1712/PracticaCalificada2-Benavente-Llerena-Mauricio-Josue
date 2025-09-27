using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalInmobiliario.Models
{
    public enum EstadoVisita { Solicitada, Confirmada, Cancelada }

    public class Visita
    {
        public int Id { get; set; }

        [Required]
        public int InmuebleId { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        public DateTime FechaInicio { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime FechaFin { get; set; }

        public EstadoVisita Estado { get; set; }

        [StringLength(250)]
        public string? Notas { get; set; }

        public Inmueble? Inmueble { get; set; }
    }
}
