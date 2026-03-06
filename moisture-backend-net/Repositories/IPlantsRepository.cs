using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Repositories;

public enum AddDeviceToPlantResult { Success, NotFound, AlreadyLinked }

public interface IPlantsRepository
{
    Task<(IReadOnlyList<Plant> Items, int Total)> ListAsync(
        string? q,
        string? status,
        bool? watering,
        string? species,
        string? sort,
        string? order,
        int offset,
        int limit,
        CancellationToken cancellationToken = default);

    Task<Plant?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Plant> AddAsync(Plant plant, CancellationToken cancellationToken = default);

    Task<Plant?> UpdateAsync(int id, UpdatePlantRequestDto dto, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<Plant?> ToggleWaterAsync(int id, int? deviceId, CancellationToken cancellationToken = default);

    Task<AddDeviceToPlantResult> AddDeviceToPlantAsync(int plantId, int deviceId, CancellationToken cancellationToken = default);

    Task<bool> RemoveDeviceFromPlantAsync(int plantId, int deviceId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Device>?> GetDevicesByPlantIdAsync(int plantId, CancellationToken cancellationToken = default);
}
