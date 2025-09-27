using System.ComponentModel.DataAnnotations;

namespace PortalInmobiliario.Models
{
    public enum TipoInmueble { Departamento, Casa, Oficina, Local }

    public class Inmueble
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        public string? Imagen { get; set; }
        public TipoInmueble Tipo { get; set; }

        [Required, StringLength(50)]
        public string Ciudad { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Direccion { get; set; } = string.Empty;

        public int Dormitorios { get; set; }
        public int Banos { get; set; }

        [Range(1, double.MaxValue)]
        public double MetrosCuadrados { get; set; }

        [Range(1, double.MaxValue)]
        public decimal Precio { get; set; }

        public bool Activo { get; set; }

        public ICollection<Visita> Visitas { get; set; } = new List<Visita>();
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
