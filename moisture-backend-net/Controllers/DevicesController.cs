using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;
using Moisture.Backend.Api.Services;

namespace Moisture.Backend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController(IDevicesService devicesService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? status,
        [FromQuery] int? deviceType,
        [FromQuery] int offset = 0,
        [FromQuery] int limit = 20,
        CancellationToken cancellationToken = default)
    {
        DeviceStatus? statusEnum = null;
        if (status.HasValue)
        {
            if (!Enum.IsDefined(typeof(DeviceStatus), status.Value))
                return BadRequest(new { error = "Invalid status value" });
            statusEnum = (DeviceStatus)status.Value;
        }
        DeviceType? deviceTypeEnum = null;
        if (deviceType.HasValue)
        {
            if (!Enum.IsDefined(typeof(DeviceType), deviceType.Value))
                return BadRequest(new { error = "Invalid deviceType value. Use 0-5." });
            deviceTypeEnum = (DeviceType)deviceType.Value;
        }
        var result = await devicesService.GetAllAsync(statusEnum, deviceTypeEnum, offset, limit, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken = default)
    {
        var device = await devicesService.GetByIdAsync(id, cancellationToken);
        if (device is null) return NotFound(new { error = "Device not found" });
        return Ok(device);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDeviceRequestDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var created = await devicesService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetOne), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDeviceRequestDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var device = await devicesService.UpdateAsync(id, dto, cancellationToken);
            if (device is null) return NotFound(new { error = "Device not found" });
            return Ok(device);
        }
        catch (ArgumentException)
        {
            return BadRequest(new { error = "Invalid deviceType or validation failed" });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var ok = await devicesService.DeleteAsync(id, cancellationToken);
        if (!ok) return NotFound(new { error = "Device not found" });
        return NoContent();
    }
}
