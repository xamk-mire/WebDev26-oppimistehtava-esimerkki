using Microsoft.EntityFrameworkCore;
using Moisture.Backend.Api.Data;
using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Repositories;

public class DevicesRepository(AppDbContext db) : IDevicesRepository
{
    public async Task<(IReadOnlyList<Device> Items, int Total)> GetAllAsync(
        DeviceStatus? status,
        DeviceType? deviceType,
        int offset,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var query = db.Devices.AsQueryable();

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);
        if (deviceType.HasValue)
            query = query.Where(d => d.Type == deviceType.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(d => d.Id)
            .Skip(offset)
            .Take(limit)
            .ToListAsync(cancellationToken);
        return (items, total);
    }

    public Task<Device?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => db.Devices.Include(d => d.Plants)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public async Task<Device> AddAsync(Device device, CancellationToken cancellationToken = default)
    {
        db.Devices.Add(device);
        await db.SaveChangesAsync(cancellationToken);
        return device;
    }

    public async Task<Device?> UpdateAsync(int id, UpdateDeviceRequestDto dto, CancellationToken cancellationToken = default)
    {
        var device = await db.Devices.FindAsync([id], cancellationToken);
        if (device is null) return null;

        if (dto.DeviceType is { } type) device.Type = type;
        if (dto.Status is { } status) device.Status = status;
        if (dto.Battery is { } b) device.Battery = b;
        if (dto.Watering is { } w) device.Watering = w;
        if (dto.Moisture is { } m) device.Moisture = m;
        device.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return device;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var device = await db.Devices.FindAsync([id], cancellationToken);
        if (device is null) return false;
        db.Devices.Remove(device);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
