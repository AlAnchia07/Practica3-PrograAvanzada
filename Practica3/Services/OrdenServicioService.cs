using Practica3.Models;
using Practica3.Repositories.Interfaces;
using Practica3.DTOs;
using Practica3.Services.Interfaces;
namespace Practica3.Services
{
    public class OrdenServicioService : IOrdenServicioService
    {
        private readonly IOrdenServicioRepository _ordenServicioRepository;
        private readonly IClienteRepository _clienteRepository;
        private readonly ITipoServicioRepository _tipoServicioRepository;

        public OrdenServicioService(
            IOrdenServicioRepository ordenServicioRepository,
            IClienteRepository clienteRepository,
            ITipoServicioRepository tipoServicioRepository)
        {
            _ordenServicioRepository = ordenServicioRepository;
            _clienteRepository = clienteRepository;
            _tipoServicioRepository = tipoServicioRepository;
        }

        //Get Ordenes
        public async Task<IEnumerable<OrdenServicio>> GetAllOrdenesAsync(EstadoOrden? estado = null)
        {
            return await _ordenServicioRepository.GetAllAsync(estado);
        }

        //POST OrdenServicio
        public async Task<OrdenServicio> AddOrdenServicioAsync(
        OrdenServicioDto dto)
        {
            await ValidateReferencesAsync(dto);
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
            return await _ordenServicioRepository.GetByIdAsync(ordenServicio.Id)
                ?? throw new InvalidOperationException("No se pudo volver a consultar la orden recién creada.");
        }

        //PUT OrdenServicio
        public async Task UpdateOrdenServicioAsync(int id, OrdenServicioDto dto)
        {
            var ordenServicio = await _ordenServicioRepository.GetByIdAsync(id);
            if (ordenServicio == null)
            {
                throw new KeyNotFoundException("Orden de servicio no encontrada.");
            }

            if (ordenServicio.Estado == EstadoOrden.Entregado)
            {
                throw new InvalidOperationException("No se pueden modificar órdenes entregadas.");
            }

            await ValidateReferencesAsync(dto);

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
                throw new KeyNotFoundException("Orden de servicio no encontrada.");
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
                throw new KeyNotFoundException("Orden de servicio no encontrada.");
            }

            if (!Enum.IsDefined(typeof(EstadoOrden), nuevoEstado))
            {
                throw new ArgumentException("El estado indicado no es válido.", nameof(nuevoEstado));
            }

            if (ordenServicio.Estado == EstadoOrden.Entregado)
            {
                throw new InvalidOperationException("Una orden entregada no puede cambiar de estado.");
            }

            if ((int)nuevoEstado != (int)ordenServicio.Estado + 1)
                throw new InvalidOperationException("La orden debe avanzar al siguiente estado.");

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
                throw new KeyNotFoundException("Orden de servicio no encontrada.");
            }
            return ordenServicio;

        }

        private async Task ValidateReferencesAsync(OrdenServicioDto dto)
        {
            if (await _clienteRepository.GetByIdAsync(dto.ClienteId) == null)
                throw new ArgumentException("El cliente indicado no existe.", nameof(dto.ClienteId));

            if (await _tipoServicioRepository.GetByIdAsync(dto.TipoServicioId) == null)
                throw new ArgumentException("El tipo de servicio indicado no existe.", nameof(dto.TipoServicioId));
        }

    }

}
