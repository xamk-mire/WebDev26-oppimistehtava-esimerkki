namespace Moisture.Backend.Api.Models.Entities;

public enum DeviceStatus
{
    Ok,
    Fault,
    Offline
}

public class Device
{
    public int Id { get; set; }
    public DeviceStatus Status { get; set; } = DeviceStatus.Ok;
    public int Battery { get; set; }
    public bool Watering { get; set; }
    public int Moisture { get; set; }

    public int PlantId { get; set; }
    public Plant Plant { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

