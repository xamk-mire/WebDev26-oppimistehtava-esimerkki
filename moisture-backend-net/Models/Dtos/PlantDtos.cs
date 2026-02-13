using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Models.Dtos;

public record DeviceDto(
    int Id,
    string Status,
    int Battery,
    bool Watering,
    int Moisture
);

public record PlantDto(
    int Id,
    string Name,
    string Species,
    string? Location,
    string? Notes,
    DeviceDto Device
);

public record PagedPlantsResponseDto(
    int Total,
    int Offset,
    int Limit,
    IReadOnlyList<PlantDto> Items
);

public static class PlantMapping
{
    public static PlantDto ToDto(this Plant plant)
    {
        var d = plant.Device;
        return new PlantDto(
            plant.Id,
            plant.Name,
            plant.Species,
            plant.Location,
            plant.Notes,
            new DeviceDto(
                d.Id,
                d.Status.ToString().ToLowerInvariant(),
                d.Battery,
                d.Watering,
                d.Moisture
            )
        );
    }
}

