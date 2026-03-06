using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Models.Dtos;

public record PlantDto(
    int Id,
    string Name,
    string Species,
    string? Location,
    string? Notes,
    IReadOnlyList<DeviceDto> Devices
);

public record UpdatePlantRequestDto(
    string? Name,
    string? Species,
    string? Location,
    string? Notes
);

public record CreatePlantRequestDto(
    string Name,
    string Species,
    string? Location,
    string? Notes,
    IReadOnlyList<int>? DeviceIds
);

public record PagedPlantsResponseDto(
    int Total,
    int Offset,
    int Limit,
    IReadOnlyList<PlantDto> Items
);

public static class PlantMapping
{
    public static DeviceDto ToDto(this Device d)
    {
        return new DeviceDto(
            d.Id,
            d.Type,
            d.Status,
            d.Battery,
            d.Watering,
            d.Moisture
        );
    }

    public static PlantDto ToDto(this Plant plant)
    {
        var devices = plant.Devices?.Select(ToDto).ToList() ?? new List<DeviceDto>();
        return new PlantDto(
            plant.Id,
            plant.Name,
            plant.Species,
            plant.Location,
            plant.Notes,
            devices
        );
    }
}
