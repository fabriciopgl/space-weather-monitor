using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceMonitor.Application.Features.SpaceWeather.Domain;

namespace SpaceMonitor.Infrastructure.Persistence.Configurations;

public class CoronalMassEjectionConfiguration : IEntityTypeConfiguration<CoronalMassEjection>
{
    public void Configure(EntityTypeBuilder<CoronalMassEjection> builder)
    {
        builder.ToTable("coronal_mass_ejections");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.ActivityId)
            .HasColumnName("activity_id")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.StartTime)
            .HasColumnName("start_time")
            .IsRequired();

        builder.Property(x => x.SourceLocation)
            .HasColumnName("source_location")
            .HasMaxLength(50);

        builder.Property(x => x.ActiveRegionNum)
            .HasColumnName("active_region_num");

        builder.Property(x => x.Note)
            .HasColumnName("note");

        builder.Property(x => x.Link)
            .HasColumnName("link")
            .HasMaxLength(500);

        builder.Property(x => x.Speed)
            .HasColumnName("speed");

        builder.Property(x => x.HalfAngle)
            .HasColumnName("half_angle");

        builder.Property(x => x.Latitude)
            .HasColumnName("latitude");

        builder.Property(x => x.Longitude)
            .HasColumnName("longitude");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasIndex(x => x.ActivityId)
            .IsUnique();

        builder.HasIndex(x => x.StartTime);
    }
}
