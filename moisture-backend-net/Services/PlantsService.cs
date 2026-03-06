using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;
using Moisture.Backend.Api.Repositories;

namespace Moisture.Backend.Api.Services;

public class PlantsService(IPlantsRepository repo, IDevicesRepository devicesRepo) : IPlantsService
{
    public async Task<PagedPlantsResponseDto> ListAsync(
        string? q,
        string? status,
        bool? watering,
        string? species,
        string? sort,
        string? order,
        int offset,
        int limit,
        CancellationToken cancellationToken = default)
    {
        if (limit <= 0 || limit > 100) limit = 20;
        if (offset < 0) offset = 0;

        var (items, total) = await repo.ListAsync(
            q, status, watering, species, sort, order, offset, limit, cancellationToken);
        var dtoItems = items.Select(p => p.ToDto()).ToList();
        return new PagedPlantsResponseDto(Total: total, Offset: offset, Limit: limit, Items: dtoItems);
    }

    public async Task<PlantDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var plant = await repo.GetByIdAsync(id, cancellationToken);
        return plant?.ToDto();
    }

    public async Task<PlantDto> CreateAsync(CreatePlantRequestDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Name is required.", nameof(dto));
        if (string.IsNullOrWhiteSpace(dto.Species))
            throw new ArgumentException("Species is required.", nameof(dto));

        if (dto.DeviceIds is { Count: > 0 })
        {
            foreach (var deviceId in dto.DeviceIds)
            {
                var device = await devicesRepo.GetByIdAsync(deviceId, cancellationToken);
                if (device is null)
                    throw new ArgumentException($"Device not found: {deviceId}.", nameof(dto));
            }
        }

        var plant = new Plant
        {
            Name = dto.Name.Trim(),
            Species = dto.Species.Trim(),
            Location = string.IsNullOrWhiteSpace(dto.Location) ? null : dto.Location.Trim(),
            Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim()
        };

        var saved = await repo.AddAsync(plant, cancellationToken);

        if (dto.DeviceIds is { Count: > 0 })
        {
            foreach (var deviceId in dto.DeviceIds)
                await repo.AddDeviceToPlantAsync(saved.Id, deviceId, cancellationToken);
            var updated = await repo.GetByIdAsync(saved.Id, cancellationToken);
            return updated!.ToDto();
        }

        return saved.ToDto();
    }

    public async Task<PlantDto?> UpdateAsync(int id, UpdatePlantRequestDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Name is { } n && string.IsNullOrWhiteSpace(n))
            throw new ArgumentException("Name cannot be empty.", nameof(dto));
        if (dto.Species is { } s && string.IsNullOrWhiteSpace(s))
            throw new ArgumentException("Species cannot be empty.", nameof(dto));

        var plant = await repo.UpdateAsync(id, dto, cancellationToken);
        return plant?.ToDto();
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => repo.DeleteAsync(id, cancellationToken);

    public async Task<PlantDto?> ToggleWaterAsync(int id, int? deviceId, CancellationToken cancellationToken = default)
    {
        var plant = await repo.ToggleWaterAsync(id, deviceId, cancellationToken);
        return plant?.ToDto();
    }

    public async Task<IReadOnlyList<DeviceDto>?> GetDevicesByPlantIdAsync(int plantId, CancellationToken cancellationToken = default)
    {
        var devices = await repo.GetDevicesByPlantIdAsync(plantId, cancellationToken);
        return devices?.Select(PlantMapping.ToDto).ToList();
    }

    public Task<AddDeviceToPlantResult> AddDeviceToPlantAsync(int plantId, int deviceId, CancellationToken cancellationToken = default)
        => repo.AddDeviceToPlantAsync(plantId, deviceId, cancellationToken);

    public Task<bool> RemoveDeviceFromPlantAsync(int plantId, int deviceId, CancellationToken cancellationToken = default)
        => repo.RemoveDeviceFromPlantAsync(plantId, deviceId, cancellationToken);
}
