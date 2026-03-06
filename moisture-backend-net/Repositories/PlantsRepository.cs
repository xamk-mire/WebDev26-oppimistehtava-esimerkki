using Microsoft.EntityFrameworkCore;
using Moisture.Backend.Api.Data;
using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Repositories;

public class PlantsRepository(AppDbContext db) : IPlantsRepository
{
    public async Task<(IReadOnlyList<Plant> Items, int Total)> ListAsync(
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
        var query = db.Plants.Include(p => p.Devices).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, $"%{q}%") ||
                EF.Functions.ILike(p.Species, $"%{q}%") ||
                (p.Location != null && EF.Functions.ILike(p.Location, $"%{q}%")) ||
                (p.Notes != null && EF.Functions.ILike(p.Notes, $"%{q}%")));
        }

        if (!string.IsNullOrWhiteSpace(species))
            query = query.Where(p => p.Species == species);

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<DeviceStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(p => p.Devices.Any(d => d.Status == parsedStatus));
        }

        if (watering is not null)
            query = query.Where(p => p.Devices.Any(d => d.Watering == watering));

        var sortKey = sort ?? "name";
        var sortOrder = (order ?? "asc").ToLowerInvariant();
        query = (sortKey, sortOrder) switch
        {
            ("species", "desc") => query.OrderByDescending(p => p.Species),
            ("species", _) => query.OrderBy(p => p.Species),
            ("createdAt", "desc") => query.OrderByDescending(p => p.CreatedAt),
            ("createdAt", _) => query.OrderBy(p => p.CreatedAt),
            ("updatedAt", "desc") => query.OrderByDescending(p => p.UpdatedAt),
            ("updatedAt", _) => query.OrderBy(p => p.UpdatedAt),
            ("moisture", "desc") => query.OrderByDescending(p => p.Devices.Any() ? p.Devices.Max(d => d.Moisture) : 0),
            ("moisture", _) => query.OrderBy(p => p.Devices.Any() ? p.Devices.Max(d => d.Moisture) : 0),
            ("battery", "desc") => query.OrderByDescending(p => p.Devices.Any() ? p.Devices.Max(d => d.Battery) : 0),
            ("battery", _) => query.OrderBy(p => p.Devices.Any() ? p.Devices.Max(d => d.Battery) : 0),
            ("name", "desc") => query.OrderByDescending(p => p.Name),
            _ => query.OrderBy(p => p.Name)
        };

        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip(offset).Take(limit).ToListAsync(cancellationToken);
        return (items, total);
    }

    public Task<Plant?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => db.Plants.Include(p => p.Devices)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<Plant> AddAsync(Plant plant, CancellationToken cancellationToken = default)
    {
        db.Plants.Add(plant);
        await db.SaveChangesAsync(cancellationToken);
        return plant;
    }

    public async Task<Plant?> UpdateAsync(int id, UpdatePlantRequestDto dto, CancellationToken cancellationToken = default)
    {
        var plant = await db.Plants.Include(p => p.Devices)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (plant is null) return null;

        if (dto.Name is { } name) plant.Name = name;
        if (dto.Species is { } species) plant.Species = species;
        if (dto.Location is { } loc) plant.Location = loc;
        if (dto.Notes is { } notes) plant.Notes = notes;
        plant.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return plant;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var plant = await db.Plants.FindAsync([id], cancellationToken);
        if (plant is null) return false;
        db.Plants.Remove(plant);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<Plant?> ToggleWaterAsync(int id, int? deviceId, CancellationToken cancellationToken = default)
    {
        var plant = await db.Plants.Include(p => p.Devices)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (plant is null) return null;

        var wateringDevices = plant.Devices.Where(d => d.Type == DeviceType.Watering).ToList();
        if (wateringDevices.Count == 0) return plant;

        if (deviceId.HasValue)
        {
            var dev = wateringDevices.FirstOrDefault(d => d.Id == deviceId.Value);
            if (dev is null) return null;
            dev.Watering = !dev.Watering;
            dev.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            foreach (var d in wateringDevices)
            {
                d.Watering = !d.Watering;
                d.UpdatedAt = DateTime.UtcNow;
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        return plant;
    }

    public async Task<AddDeviceToPlantResult> AddDeviceToPlantAsync(int plantId, int deviceId, CancellationToken cancellationToken = default)
    {
        var plant = await db.Plants.Include(p => p.Devices)
            .FirstOrDefaultAsync(p => p.Id == plantId, cancellationToken);
        var device = await db.Devices.FindAsync([deviceId], cancellationToken);
        if (plant is null || device is null) return AddDeviceToPlantResult.NotFound;
        if (plant.Devices.Any(d => d.Id == deviceId)) return AddDeviceToPlantResult.AlreadyLinked;

        plant.Devices.Add(device);
        await db.SaveChangesAsync(cancellationToken);
        return AddDeviceToPlantResult.Success;
    }

    public async Task<bool> RemoveDeviceFromPlantAsync(int plantId, int deviceId, CancellationToken cancellationToken = default)
    {
        var plant = await db.Plants.Include(p => p.Devices)
            .FirstOrDefaultAsync(p => p.Id == plantId, cancellationToken);
        if (plant is null) return false;

        var device = plant.Devices.FirstOrDefault(d => d.Id == deviceId);
        if (device is null) return false;

        plant.Devices.Remove(device);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<Device>?> GetDevicesByPlantIdAsync(int plantId, CancellationToken cancellationToken = default)
    {
        var plant = await db.Plants.Include(p => p.Devices)
            .FirstOrDefaultAsync(p => p.Id == plantId, cancellationToken);
        return plant?.Devices?.ToList();
    }
}
