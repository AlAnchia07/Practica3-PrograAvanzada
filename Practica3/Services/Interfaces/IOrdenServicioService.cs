using Practica3.DTOs;
using Practica3.Models;

namespace Practica3.Services.Interfaces;

public interface IOrdenServicioService
{
    Task<IEnumerable<OrdenServicio>> GetAllOrdenesAsync(EstadoOrden? estado = null);
    Task<OrdenServicio> AddOrdenServicioAsync(OrdenServicioDto dto);
    Task UpdateOrdenServicioAsync(int id, OrdenServicioDto dto);
    Task DeleteOrdenServicioAsync(int id);
    Task UpdateEstadoOrdenServicioAsync(int id, EstadoOrden nuevoEstado);
    Task<OrdenServicio> GetOrdenServicioByIdAsync(int id);
}
