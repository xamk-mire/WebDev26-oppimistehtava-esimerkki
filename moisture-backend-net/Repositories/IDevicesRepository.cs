using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Repositories;

public interface IDevicesRepository
{
    Task<(IReadOnlyList<Device> Items, int Total)> GetAllAsync(
        DeviceStatus? status,
        DeviceType? deviceType,
        int offset,
        int limit,
        CancellationToken cancellationToken = default);

    Task<Device?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Device> AddAsync(Device device, CancellationToken cancellationToken = default);

    Task<Device?> UpdateAsync(int id, UpdateDeviceRequestDto dto, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
