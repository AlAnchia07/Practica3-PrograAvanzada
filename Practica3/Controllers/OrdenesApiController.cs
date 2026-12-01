using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Practica3.DTOs;
using Practica3.Models;
using Practica3.Services.Interfaces;

namespace Practica3.Controllers;

[ApiController]
[Route("api/ordenes")]
[Authorize(Policy = "TechRepairManagement")]
public class OrdenesApiController : ControllerBase
{
    private readonly IOrdenServicioService _ordenes;
    private readonly ILogger<OrdenesApiController> _logger;

    public OrdenesApiController(IOrdenServicioService ordenes, ILogger<OrdenesApiController> logger)
    {
        _ordenes = ordenes;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrdenServicioResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<OrdenServicioResponseDto>>> GetAll([FromQuery] EstadoOrden? estado)
    {
        try
        {
            var ordenes = await _ordenes.GetAllOrdenesAsync(estado);
            return Ok(ordenes.Select(OrdenServicioResponseDto.FromModel));
        }
        catch (Exception ex)
        {
            return UnexpectedError(ex);
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrdenServicioResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenServicioResponseDto>> GetById(int id)
    {
        try
        {
            var orden = await _ordenes.GetOrdenServicioByIdAsync(id);
            return Ok(OrdenServicioResponseDto.FromModel(orden));
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: ex.Message);
        }
        catch (Exception ex)
        {
            return UnexpectedError(ex);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrdenServicioResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrdenServicioResponseDto>> Create([FromBody] OrdenServicioDto dto)
    {
        try
        {
            var creada = await _ordenes.AddOrdenServicioAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creada.Id }, OrdenServicioResponseDto.FromModel(creada));
        }
        catch (ArgumentException ex)
        {
            return ValidationProblem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (Exception ex)
        {
            return UnexpectedError(ex);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] OrdenServicioDto dto)
    {
        try
        {
            await _ordenes.UpdateOrdenServicioAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: ex.Message);
        }
        catch (ArgumentException ex)
        {
            return ValidationProblem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (Exception ex)
        {
            return UnexpectedError(ex);
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _ordenes.DeleteOrdenServicioAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: ex.Message);
        }
        catch (Exception ex)
        {
            return UnexpectedError(ex);
        }
    }

    [HttpPut("{id:int}/estado")]
    [ProducesResponseType(typeof(OrdenServicioResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrdenServicioResponseDto>> UpdateState(int id, [FromBody] ActualizarEstadoOrdenDto dto)
    {
        try
        {
            if (dto.Estado is null)
                return ValidationProblem(detail: "Debe indicar el estado nuevo.", statusCode: StatusCodes.Status400BadRequest);

            await _ordenes.UpdateEstadoOrdenServicioAsync(id, dto.Estado.Value);
            var actualizada = await _ordenes.GetOrdenServicioByIdAsync(id);
            return Ok(OrdenServicioResponseDto.FromModel(actualizada));
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: ex.Message);
        }
        catch (ArgumentException ex)
        {
            return ValidationProblem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (Exception ex)
        {
            return UnexpectedError(ex);
        }
    }

    private ObjectResult UnexpectedError(Exception exception)
    {
        _logger.LogError(exception, "Error inesperado al procesar una petición de órdenes.");
        return Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Ocurrió un error interno. Intente nuevamente.");
    }
}
