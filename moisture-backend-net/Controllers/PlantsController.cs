using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Services;

namespace Moisture.Backend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlantsController(IPlantsService plantsService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? q,
        [FromQuery] string? status,
        [FromQuery] bool? watering,
        [FromQuery] string? species,
        [FromQuery] string? sort,
        [FromQuery] string? order,
        [FromQuery] int offset = 0,
        [FromQuery] int limit = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await plantsService.ListAsync(
            q, status, watering, species, sort, order, offset, limit, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
    {
        var plant = await plantsService.GetByIdAsync(id, cancellationToken);
        if (plant is null) return NotFound(new { error = "Plant not found" });
        return Ok(plant);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PlantDto dto, CancellationToken cancellationToken)
    {
        var created = await plantsService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetOne), new { id = created.Id }, created);
    }

    [HttpPost("{id:int}/water")]
    public async Task<IActionResult> ToggleWater(int id, CancellationToken cancellationToken)
    {
        var plant = await plantsService.ToggleWaterAsync(id, cancellationToken);
        if (plant is null) return NotFound(new { error = "Plant not found" });
        return Ok(plant);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var ok = await plantsService.DeleteAsync(id, cancellationToken);
        if (!ok) return NotFound(new { error = "Plant not found" });
        return NoContent();
    }
}

