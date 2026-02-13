using Microsoft.EntityFrameworkCore;
using Moisture.Backend.Api.Data;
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
        var query = db.Plants
            .Include(p => p.Device)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, $"%{q}%") ||
                EF.Functions.ILike(p.Species, $"%{q}%") ||
                (p.Location != null && EF.Functions.ILike(p.Location, $"%{q}%")) ||
                (p.Notes != null && EF.Functions.ILike(p.Notes, $"%{q}%")));
        }

        if (!string.IsNullOrWhiteSpace(species))
        {
            query = query.Where(p => p.Species == species);
        }

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<DeviceStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(p => p.Device.Status == parsedStatus);
        }

        if (watering is not null)
        {
            query = query.Where(p => p.Device.Watering == watering);
        }

        // Sorting (yksinkertainen versio)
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
            ("moisture", "desc") => query.OrderByDescending(p => p.Device.Moisture),
            ("moisture", _) => query.OrderBy(p => p.Device.Moisture),
            ("battery", "desc") => query.OrderByDescending(p => p.Device.Battery),
            ("battery", _) => query.OrderBy(p => p.Device.Battery),
            ("name", "desc") => query.OrderByDescending(p => p.Name),
            _ => query.OrderBy(p => p.Name)
        };

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip(offset)
            .Take(limit)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public Task<Plant?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => db.Plants.Include(p => p.Device)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<Plant> AddAsync(Plant plant, CancellationToken cancellationToken = default)
    {
        db.Plants.Add(plant);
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

    public async Task<Plant?> ToggleWaterAsync(int id, CancellationToken cancellationToken = default)
    {
        var plant = await db.Plants.Include(p => p.Device)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (plant is null || plant.Device is null) return null;

        plant.Device.Watering = !plant.Device.Watering;
        plant.Device.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return plant;
    }
}

