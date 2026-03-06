using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Models.Dtos;

public record DeviceDto(
    int Id,
    DeviceType DeviceType,
    DeviceStatus Status,
    int Battery,
    bool Watering,
    int Moisture
);

public record CreateDeviceRequestDto(
    DeviceType DeviceType,
    DeviceStatus? Status = null,
    int? Battery = null,
    bool? Watering = null,
    int? Moisture = null
);

public record UpdateDeviceRequestDto(
    DeviceType? DeviceType = null,
    DeviceStatus? Status = null,
    int? Battery = null,
    bool? Watering = null,
    int? Moisture = null
);

public record PagedDevicesResponseDto(
    int Total,
    int Offset,
    int Limit,
    IReadOnlyList<DeviceDto> Items
);
