using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;
using Moisture.Backend.Api.Repositories;

namespace Moisture.Backend.Api.Services;

public class PlantsService(IPlantsRepository repo) : IPlantsService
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

        return new PagedPlantsResponseDto(
            Total: total,
            Offset: offset,
            Limit: limit,
            Items: dtoItems
        );
    }

    public async Task<PlantDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var plant = await repo.GetByIdAsync(id, cancellationToken);
        return plant?.ToDto();
    }

    public async Task<PlantDto> CreateAsync(PlantDto plantDto, CancellationToken cancellationToken = default)
    {
        var entity = new Plant
        {
            Name = plantDto.Name,
            Species = plantDto.Species,
            Location = plantDto.Location,
            Notes = plantDto.Notes,
            Device = new Device
            {
                Status = Enum.TryParse<DeviceStatus>(plantDto.Device.Status, true, out var s) ? s : DeviceStatus.Ok,
                Battery = plantDto.Device.Battery,
                Watering = plantDto.Device.Watering,
                Moisture = plantDto.Device.Moisture
            }
        };

        var saved = await repo.AddAsync(entity, cancellationToken);
        return saved.ToDto();
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => repo.DeleteAsync(id, cancellationToken);

    public async Task<PlantDto?> ToggleWaterAsync(int id, CancellationToken cancellationToken = default)
    {
        var plant = await repo.ToggleWaterAsync(id, cancellationToken);
        return plant?.ToDto();
    }
}

