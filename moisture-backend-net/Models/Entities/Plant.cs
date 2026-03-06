namespace Moisture.Backend.Api.Models.Entities;

public class Plant
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Species { get; set; } = default!;
    public string? Location { get; set; }
    public string? Notes { get; set; }

    public ICollection<Device> Devices { get; set; } = new List<Device>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
