using System.ComponentModel.DataAnnotations;

namespace Practica3.DTOs
{
    public class OrdenServicioDto
    {
        [Required, StringLength(100)]
        public string Equipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción del problema es obligatoria")]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue,
            ErrorMessage = "El costo debe ser mayor a cero")]
        public decimal CostoEstimado { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente")]
        public int ClienteId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo de servicio")]
        public int TipoServicioId { get; set; }
    }
}
