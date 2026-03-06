using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Repositories;
using Moisture.Backend.Api.Services;

namespace Moisture.Backend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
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
    public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken = default)
    {
        var plant = await plantsService.GetByIdAsync(id, cancellationToken);
        if (plant is null) return NotFound(new { error = "Plant not found" });
        return Ok(plant);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePlantRequestDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var created = await plantsService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetOne), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePlantRequestDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var plant = await plantsService.UpdateAsync(id, dto, cancellationToken);
            if (plant is null) return NotFound(new { error = "Plant not found" });
            return Ok(plant);
        }
        catch (ArgumentException)
        {
            return BadRequest(new { error = "Validation failed" });
        }
    }

    [HttpPost("{id:int}/water")]
    public async Task<IActionResult> ToggleWater(
        int id,
        [FromQuery] int? deviceId,
        CancellationToken cancellationToken = default)
    {
        var plant = await plantsService.ToggleWaterAsync(id, deviceId, cancellationToken);
        if (plant is null) return NotFound(new { error = "Plant not found" });
        return Ok(plant);
    }

    [HttpGet("{id:int}/devices")]
    public async Task<IActionResult> GetDevices(int id, CancellationToken cancellationToken = default)
    {
        var devices = await plantsService.GetDevicesByPlantIdAsync(id, cancellationToken);
        if (devices is null) return NotFound(new { error = "Plant not found" });
        return Ok(devices);
    }

    [HttpPost("{id:int}/devices/{deviceId:int}")]
    public async Task<IActionResult> LinkDevice(int id, int deviceId, CancellationToken cancellationToken = default)
    {
        var result = await plantsService.AddDeviceToPlantAsync(id, deviceId, cancellationToken);
        return result switch
        {
            AddDeviceToPlantResult.Success => NoContent(),
            AddDeviceToPlantResult.AlreadyLinked => Conflict(new { error = "Device is already linked to this plant" }),
            _ => NotFound(new { error = "Plant or device not found" })
        };
    }

    [HttpDelete("{id:int}/devices/{deviceId:int}")]
    public async Task<IActionResult> UnlinkDevice(int id, int deviceId, CancellationToken cancellationToken = default)
    {
        var ok = await plantsService.RemoveDeviceFromPlantAsync(id, deviceId, cancellationToken);
        if (!ok) return NotFound(new { error = "Plant or device not found, or not linked" });
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var ok = await plantsService.DeleteAsync(id, cancellationToken);
        if (!ok) return NotFound(new { error = "Plant not found" });
        return NoContent();
    }
}
