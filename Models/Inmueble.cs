using System.ComponentModel.DataAnnotations;

namespace PortalInmobiliario.Models
{
    public enum TipoInmueble { Departamento, Casa, Oficina, Local }

    public class Inmueble
    {
        public int Id { get; set; }

        [Required]
        public string Codigo { get; set; } = null!;

        [Required]
        public string Titulo { get; set; } = null!;

        public string? Imagen { get; set; }

        public TipoInmueble Tipo { get; set; }

        [Required]
        public string Ciudad { get; set; } = null!;

        public string? Direccion { get; set; }

        [Range(0,int.MaxValue)]
        public int Dormitorios { get; set; }

        [Range(0,int.MaxValue)]
        public int Banos { get; set; }

        [Range(0.01,double.MaxValue)]
        public double MetrosCuadrados { get; set; }

        [Range(0.01,double.MaxValue)]
        public decimal Precio { get; set; }

        public bool Activo { get; set; } = true;
    }
}
