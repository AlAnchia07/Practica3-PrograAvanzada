using Moq;
using Practica3.DTOs;
using Practica3.Models;
using Practica3.Repositories.Interfaces;
using Practica3.Services;
using Xunit;

public class OrdenServicioServiceTests
{
    // Mock = repositorio falso que tú controlas. Nunca toca la base de datos.
    private readonly Mock<IOrdenServicioRepository> _repo = new();
    private readonly OrdenServicioService _service;

    public OrdenServicioServiceTests()
    {
        // xUnit crea una instancia nueva de esta clase por cada prueba,
        // así que el mock y el service siempre empiezan limpios.
        _service = new OrdenServicioService(_repo.Object);
    }

    // Método auxiliar para no repetir la creación de una orden
    private static OrdenServicio CrearOrden(EstadoOrden estado) =>
        new()
        {
            Id = 1,
            Equipo = "Laptop",
            Descripcion = "No enciende",
            CostoEstimado = 50,
            Estado = estado
        };

    [Fact]
    public async Task Add_CreaOrdenPendienteConFechaDeIngreso()
    {
        OrdenServicio? guardada = null;

        // Callback captura el objeto que el service le pasa al repositorio
        _repo.Setup(r => r.AddAsync(It.IsAny<OrdenServicio>()))
             .Callback<OrdenServicio>(o => guardada = o)
             .Returns(Task.CompletedTask);

        await _service.AddOrdenServicioAsync(new OrdenServicioDto
        {
            Equipo = "Laptop",
            Descripcion = "No enciende",
            CostoEstimado = 50,
            ClienteId = 1,
            TipoServicioId = 1
        });

        Assert.NotNull(guardada);
        Assert.Equal(EstadoOrden.Pendiente, guardada!.Estado);
        Assert.Equal("Laptop", guardada.Equipo);
        // DateTime.Now nunca es exacto, por eso se compara contra un rango
        Assert.True((DateTime.Now - guardada.FechaIngreso).TotalSeconds < 5);
    }

    [Fact]
    public async Task Update_LanzaExcepcion_SiLaOrdenNoExiste()
    {
        // Simula que el repositorio no encuentra nada
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((OrdenServicio?)null);

        await Assert.ThrowsAsync<Exception>(
            () => _service.UpdateOrdenServicioAsync(99, new OrdenServicioDto()));
    }

    [Fact]
    public async Task Update_LanzaExcepcion_SiLaOrdenYaFueEntregada_YNoGuarda()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
             .ReturnsAsync(CrearOrden(EstadoOrden.Entregado));

        await Assert.ThrowsAsync<Exception>(
            () => _service.UpdateOrdenServicioAsync(1, new OrdenServicioDto()));

        // Verifica que NUNCA se llamó a UpdateAsync (no se guardó nada)
        _repo.Verify(r => r.UpdateAsync(It.IsAny<OrdenServicio>()), Times.Never);
    }

    [Fact]
    public async Task Delete_EliminaOrdenPendiente()
    {
        var orden = CrearOrden(EstadoOrden.Pendiente);
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orden);

        await _service.DeleteOrdenServicioAsync(1);

        _repo.Verify(r => r.DeleteAsync(orden), Times.Once);
    }

    [Fact]
    public async Task Delete_NoPermiteEliminarOrdenEntregada()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
             .ReturnsAsync(CrearOrden(EstadoOrden.Entregado));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteOrdenServicioAsync(1));

        _repo.Verify(r => r.DeleteAsync(It.IsAny<OrdenServicio>()), Times.Never);
    }

    [Fact]
    public async Task UpdateEstado_ANuevoEstadoEntregado_AsignaFechaEntrega()
    {
        var orden = CrearOrden(EstadoOrden.Pendiente);
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orden);

        await _service.UpdateEstadoOrdenServicioAsync(1, EstadoOrden.Entregado);

        Assert.Equal(EstadoOrden.Entregado, orden.Estado);
        Assert.NotNull(orden.FechaEntrega);
        _repo.Verify(r => r.UpdateAsync(orden), Times.Once);
    }

    [Fact]
    public async Task UpdateEstado_RechazaUnEstadoQueNoExisteEnElEnum()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
             .ReturnsAsync(CrearOrden(EstadoOrden.Pendiente));

        // Un número que no corresponde a ningún valor del enum
        await Assert.ThrowsAsync<Exception>(
            () => _service.UpdateEstadoOrdenServicioAsync(1, (EstadoOrden)999));
    }
}