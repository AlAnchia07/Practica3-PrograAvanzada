using System.ComponentModel.DataAnnotations;
using Practica3.Models;

namespace Practica3.DTOs;

public class ActualizarEstadoOrdenDto
{
    [Required]
    public EstadoOrden? Estado { get; set; }
}
