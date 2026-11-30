using Practica3.Models;

namespace Practica3.DTOs;

public class OrdenServicioResponseDto
{
    public int Id { get; init; }
    public string Equipo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public decimal CostoEstimado { get; init; }
    public DateTime FechaIngreso { get; init; }
    public DateTime? FechaEntrega { get; init; }
    public EstadoOrden Estado { get; init; }
    public int ClienteId { get; init; }
    public string Cliente { get; init; } = string.Empty;
    public int TipoServicioId { get; init; }
    public string TipoServicio { get; init; } = string.Empty;

    public static OrdenServicioResponseDto FromModel(OrdenServicio orden) => new()
    {
        Id = orden.Id,
        Equipo = orden.Equipo,
        Descripcion = orden.Descripcion,
        CostoEstimado = orden.CostoEstimado,
        FechaIngreso = orden.FechaIngreso,
        FechaEntrega = orden.FechaEntrega,
        Estado = orden.Estado,
        ClienteId = orden.ClienteId,
        Cliente = orden.Cliente?.Nombre ?? string.Empty,
        TipoServicioId = orden.TipoServicioId,
        TipoServicio = orden.TipoServicio?.Nombre ?? string.Empty
    };
}
