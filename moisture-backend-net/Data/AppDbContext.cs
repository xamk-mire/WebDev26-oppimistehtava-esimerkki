using Microsoft.EntityFrameworkCore;
using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Plant> Plants => Set<Plant>();
    public DbSet<Device> Devices => Set<Device>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Plant>(entity =>
        {
            entity.HasKey(p => p.Id);
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Type).HasConversion<string>();
        });

        // Implicit many-to-many (junction table created by EF)
        modelBuilder.Entity<Plant>()
            .HasMany(p => p.Devices)
            .WithMany(d => d.Plants)
            .UsingEntity<Dictionary<string, object>>(
                "PlantDevice",
                j => j.HasOne<Device>().WithMany().HasForeignKey("DeviceId"),
                j => j.HasOne<Plant>().WithMany().HasForeignKey("PlantId"));
    }
}
