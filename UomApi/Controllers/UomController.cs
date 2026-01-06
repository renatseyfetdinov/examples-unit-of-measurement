using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UomApi.Services;
using UomApi.Services.Models;

namespace UomApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UomController : ControllerBase
{
    private readonly IUomService _uomService;
    private readonly ILogger<UomController> _logger;

    public UomController(IUomService uomService, ILogger<UomController> logger)
    {
        _uomService = uomService;
        _logger = logger;
    }

    /// <summary>
    /// Get all units of measurement
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "uom.read")]
    [ProducesResponseType(typeof(IEnumerable<UnitOfMeasurementDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<UnitOfMeasurementDto>>> GetAll([FromQuery] bool? isActive)
    {
        var uoms = await _uomService.GetAllAsync(isActive);
        return Ok(uoms);
    }

    /// <summary>
    /// Get a unit of measurement by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "uom.read")]
    [ProducesResponseType(typeof(UnitOfMeasurementDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UnitOfMeasurementDto>> GetById(Guid id)
    {
        var uom = await _uomService.GetByIdAsync(id);
        if (uom == null)
        {
            return NotFound(new { error = "Unit of measurement not found", details = $"No unit of measurement found with ID {id}" });
        }
        return Ok(uom);
    }

    /// <summary>
    /// Create a new unit of measurement
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "uom.write")]
    [ProducesResponseType(typeof(UnitOfMeasurementDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UnitOfMeasurementDto>> Create([FromBody] CreateUnitOfMeasurementRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { error = "Validation failed", details = ModelState });
        }

        try
        {
            var uom = await _uomService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = uom.Id }, uom);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = "Conflict", details = ex.Message });
        }
    }

    /// <summary>
    /// Update a unit of measurement
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "uom.write")]
    [ProducesResponseType(typeof(UnitOfMeasurementDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UnitOfMeasurementDto>> Update(Guid id, [FromBody] UpdateUnitOfMeasurementRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { error = "Validation failed", details = ModelState });
        }

        try
        {
            var uom = await _uomService.UpdateAsync(id, request);
            if (uom == null)
            {
                return NotFound(new { error = "Unit of measurement not found", details = $"No unit of measurement found with ID {id}" });
            }
            return Ok(uom);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = "Conflict", details = ex.Message });
        }
    }

    /// <summary>
    /// Delete a unit of measurement
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "uom.write")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _uomService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { error = "Unit of measurement not found", details = $"No unit of measurement found with ID {id}" });
        }
        return NoContent();
    }
}

