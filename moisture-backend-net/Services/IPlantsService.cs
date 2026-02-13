using Moisture.Backend.Api.Models.Dtos;

namespace Moisture.Backend.Api.Services;

public interface IPlantsService
{
    Task<PagedPlantsResponseDto> ListAsync(
        string? q,
        string? status,
        bool? watering,
        string? species,
        string? sort,
        string? order,
        int offset,
        int limit,
        CancellationToken cancellationToken = default);

    Task<PlantDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PlantDto> CreateAsync(PlantDto plant, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<PlantDto?> ToggleWaterAsync(int id, CancellationToken cancellationToken = default);
}

