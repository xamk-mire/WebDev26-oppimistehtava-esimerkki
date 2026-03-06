namespace Moisture.Backend.Api.Models.Entities;

public enum DeviceStatus
{
    Ok,
    Fault,
    Offline
}

public enum DeviceType
{
    Watering,
    Light,
    MoistureSensor,
    TemperatureSensor,
    HumiditySensor,
    LightSensor
}

public class Device
{
    public int Id { get; set; }
    public DeviceType Type { get; set; }
    public DeviceStatus Status { get; set; } = DeviceStatus.Ok;
    public int Battery { get; set; }
    public bool Watering { get; set; }
    public int Moisture { get; set; }

    public ICollection<Plant> Plants { get; set; } = new List<Plant>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
