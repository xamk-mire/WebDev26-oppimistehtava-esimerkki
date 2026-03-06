using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Repositories;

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

    Task<PlantDto> CreateAsync(CreatePlantRequestDto dto, CancellationToken cancellationToken = default);

    Task<PlantDto?> UpdateAsync(int id, UpdatePlantRequestDto dto, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<PlantDto?> ToggleWaterAsync(int id, int? deviceId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DeviceDto>?> GetDevicesByPlantIdAsync(int plantId, CancellationToken cancellationToken = default);

    Task<AddDeviceToPlantResult> AddDeviceToPlantAsync(int plantId, int deviceId, CancellationToken cancellationToken = default);

    Task<bool> RemoveDeviceFromPlantAsync(int plantId, int deviceId, CancellationToken cancellationToken = default);
}
