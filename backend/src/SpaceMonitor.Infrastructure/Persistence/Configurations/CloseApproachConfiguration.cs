using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceMonitor.Application.Features.AsteroidWatch.Domain;

namespace SpaceMonitor.Infrastructure.Persistence.Configurations;

public class CloseApproachConfiguration : IEntityTypeConfiguration<CloseApproach>
{
    public void Configure(EntityTypeBuilder<CloseApproach> builder)
    {
        builder.ToTable("close_approaches");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.AsteroidId)
            .HasColumnName("asteroid_id")
            .IsRequired();

        builder.Property(x => x.CloseApproachDate)
            .HasColumnName("close_approach_date")
            .IsRequired();

        builder.Property(x => x.RelativeVelocityKmPerSecond)
            .HasColumnName("relative_velocity_km_per_second")
            .IsRequired();

        builder.Property(x => x.RelativeVelocityKmPerHour)
            .HasColumnName("relative_velocity_km_per_hour")
            .IsRequired();

        builder.Property(x => x.MissDistanceKm)
            .HasColumnName("miss_distance_km")
            .IsRequired();

        builder.Property(x => x.MissDistanceLunar)
            .HasColumnName("miss_distance_lunar")
            .IsRequired();

        builder.Property(x => x.OrbitingBody)
            .HasColumnName("orbiting_body")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(x => x.CloseApproachDate);
        builder.HasIndex(x => new { x.AsteroidId, x.CloseApproachDate });
    }
}
