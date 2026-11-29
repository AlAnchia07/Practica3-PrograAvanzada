using Practica3.Models;
using Practica3.Repositories.Interfaces;
using System.Xml.Serialization;
using Practica3.DTOs;
namespace Practica3.Services
{
    public class OrdenServicioService
    {
        private readonly IOrdenServicioRepository _ordenServicioRepository;

        public OrdenServicioService(IOrdenServicioRepository ordenServicioRepository)
        {
            _ordenServicioRepository = ordenServicioRepository;
        }

        //Get Ordenes
        public async Task<IEnumerable<OrdenServicio>> GetAllOrdenesAsync()
        {
            return await _ordenServicioRepository.GetAllAsync();
        }

        //POST OrdenServicio
        public async Task AddOrdenServicioAsync(
        OrdenServicioDto dto)
        {
            var ordenServicio = new OrdenServicio
            {
                Equipo = dto.Equipo,
                Descripcion = dto.Descripcion,
                CostoEstimado = dto.CostoEstimado,
                ClienteId = dto.ClienteId,
                TipoServicioId = dto.TipoServicioId,
                FechaIngreso = DateTime.Now,
                Estado = EstadoOrden.Pendiente
            };

            await _ordenServicioRepository.AddAsync(ordenServicio);
        }

        //PUT OrdenServicio
        public async Task UpdateOrdenServicioAsync(int id, OrdenServicioDto dto)
        {
            var ordenServicio = await _ordenServicioRepository.GetByIdAsync(id);
            if (ordenServicio == null)
            {
                throw new Exception("Orden de servicio no encontrada");
            }

            if (ordenServicio.Estado == EstadoOrden.Entregado)
            {
                throw new Exception("No se pueden actualizar ordenes de servicio entregadas");
            }

            ordenServicio.Equipo = dto.Equipo;
            ordenServicio.Descripcion = dto.Descripcion;
            ordenServicio.CostoEstimado = dto.CostoEstimado;
            ordenServicio.ClienteId = dto.ClienteId;
            ordenServicio.TipoServicioId = dto.TipoServicioId;

            await _ordenServicioRepository.UpdateAsync(ordenServicio);
        }

        //DELETE OrdenServicio
        public async Task DeleteOrdenServicioAsync(int id)
        {
            var ordenServicio = await _ordenServicioRepository.GetByIdAsync(id);
            if (ordenServicio == null)
            {
                throw new Exception("Orden de servicio no encontrada");
            }
            if (ordenServicio.Estado != EstadoOrden.Pendiente)
            {
                throw new InvalidOperationException("Solo se pueden eliminar órdenes pendientes");
            }
            await _ordenServicioRepository.DeleteAsync(ordenServicio);

        }

        //PUT OrdenServicio/Estado/id
        public async Task UpdateEstadoOrdenServicioAsync(int id, EstadoOrden nuevoEstado)
        {
            var ordenServicio = await _ordenServicioRepository.GetByIdAsync(id);
            if (ordenServicio == null)
            {
                throw new Exception("Orden de servicio no encontrada");
            }

            if(!Enum.IsDefined(typeof(EstadoOrden), nuevoEstado))
            {
                throw new Exception("Estado de orden de servicio no válido");
            }

            if (ordenServicio.Estado == EstadoOrden.Entregado)
            {
                throw new InvalidOperationException("No se pueden actualizar ordenes de servicio entregadas");
            }
            ordenServicio.Estado = nuevoEstado;
            if (nuevoEstado == EstadoOrden.Entregado)
            {
                ordenServicio.FechaEntrega = DateTime.Now;
            }
            await _ordenServicioRepository.UpdateAsync(ordenServicio);
        }

        //GET OrdenServicio/id
        public async Task<OrdenServicio> GetOrdenServicioByIdAsync(int id)
        {
            var ordenServicio = await _ordenServicioRepository.GetByIdAsync(id);
            if (ordenServicio == null)
            {
                throw new Exception("Orden de servicio no encontrada");
            }
            return ordenServicio;

        }

    }

}
