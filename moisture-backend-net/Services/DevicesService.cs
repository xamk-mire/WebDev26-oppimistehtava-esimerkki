using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;
using Moisture.Backend.Api.Repositories;

namespace Moisture.Backend.Api.Services;

public class DevicesService(IDevicesRepository repo) : IDevicesService
{
    public async Task<PagedDevicesResponseDto> GetAllAsync(DeviceStatus? status, DeviceType? deviceType, int offset, int limit, CancellationToken cancellationToken = default)
    {
        if (limit <= 0 || limit > 100) limit = 20;
        if (offset < 0) offset = 0;

        var (items, total) = await repo.GetAllAsync(status, deviceType, offset, limit, cancellationToken);
        var dtoItems = items.Select(d => d.ToDto()).ToList();
        return new PagedDevicesResponseDto(Total: total, Offset: offset, Limit: limit, Items: dtoItems);
    }

    public async Task<DeviceDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var device = await repo.GetByIdAsync(id, cancellationToken);
        return device?.ToDto();
    }

    public async Task<DeviceDto> CreateAsync(CreateDeviceRequestDto dto, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(typeof(DeviceType), dto.DeviceType))
            throw new ArgumentException("Invalid deviceType. Use 0-5 (Watering, Light, MoistureSensor, TemperatureSensor, HumiditySensor, LightSensor).");

        var device = new Device
        {
            Type = dto.DeviceType,
            Status = dto.Status ?? DeviceStatus.Ok,
            Battery = Math.Clamp(dto.Battery ?? 0, 0, 100),
            Watering = dto.Watering ?? false,
            Moisture = dto.Moisture ?? 0
        };

        var saved = await repo.AddAsync(device, cancellationToken);
        return saved.ToDto();
    }

    public async Task<DeviceDto?> UpdateAsync(int id, UpdateDeviceRequestDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.DeviceType is { } dt && !Enum.IsDefined(typeof(DeviceType), dt))
            throw new ArgumentException("Invalid deviceType. Use 0-5.");

        var device = await repo.UpdateAsync(id, dto, cancellationToken);
        return device?.ToDto();
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => repo.DeleteAsync(id, cancellationToken);
}
