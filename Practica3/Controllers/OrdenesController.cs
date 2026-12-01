using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Practica3.DTOs;
using Practica3.Repositories.Interfaces;
using Practica3.Services.Interfaces;

namespace Practica3.Controllers;

[Authorize(Policy = "TechRepairManagement")]
public class OrdenesController : Controller
{
    private readonly IOrdenServicioService _ordenes;
    private readonly IClienteRepository _clientes;
    private readonly ITipoServicioRepository _tiposServicio;
    private readonly ILogger<OrdenesController> _logger;

    public OrdenesController(
        IOrdenServicioService ordenes,
        IClienteRepository clientes,
        ITipoServicioRepository tiposServicio,
        ILogger<OrdenesController> logger)
    {
        _ordenes = ordenes;
        _clientes = clientes;
        _tiposServicio = tiposServicio;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? clienteId)
    {
        await LoadFormOptionsAsync(clienteId);
        return View(new OrdenServicioDto { ClienteId = clienteId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdenServicioDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadFormOptionsAsync(dto.ClienteId);
            return View(dto);
        }

        try
        {
            await _ordenes.AddOrdenServicioAsync(dto);
            TempData["Mensaje"] = "Orden de servicio registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadFormOptionsAsync(dto.ClienteId);
            return View(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo registrar la orden de servicio.");
            ModelState.AddModelError(string.Empty, "No se pudo registrar la orden. Intente nuevamente.");
            await LoadFormOptionsAsync(dto.ClienteId);
            return View(dto);
        }
    }

    private async Task LoadFormOptionsAsync(int? selectedClienteId = null)
    {
        var clientes = await _clientes.GetAllAsync();
        var tiposServicio = await _tiposServicio.GetAllAsync();
        ViewBag.ClienteId = new SelectList(clientes, "Id", "Nombre", selectedClienteId);
        ViewBag.TipoServicioId = new SelectList(tiposServicio, "Id", "Nombre");
    }
}
