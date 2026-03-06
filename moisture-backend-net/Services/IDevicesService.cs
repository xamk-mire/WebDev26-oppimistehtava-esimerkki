using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Services;

public interface IDevicesService
{
    Task<PagedDevicesResponseDto> GetAllAsync(DeviceStatus? status, DeviceType? deviceType, int offset, int limit, CancellationToken cancellationToken = default);

    Task<DeviceDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<DeviceDto> CreateAsync(CreateDeviceRequestDto dto, CancellationToken cancellationToken = default);

    Task<DeviceDto?> UpdateAsync(int id, UpdateDeviceRequestDto dto, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
