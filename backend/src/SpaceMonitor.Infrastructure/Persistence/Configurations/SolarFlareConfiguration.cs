using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceMonitor.Application.Features.SpaceWeather.Domain;

namespace SpaceMonitor.Infrastructure.Persistence.Configurations;

public class SolarFlareConfiguration : IEntityTypeConfiguration<SolarFlare>
{
    public void Configure(EntityTypeBuilder<SolarFlare> builder)
    {
        builder.ToTable("solar_flares");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.FlareId)
            .HasColumnName("flare_id")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.BeginTime)
            .HasColumnName("begin_time")
            .IsRequired();

        builder.Property(x => x.PeakTime)
            .HasColumnName("peak_time");

        builder.Property(x => x.EndTime)
            .HasColumnName("end_time");

        builder.Property(x => x.ClassType)
            .HasColumnName("class_type")
            .HasMaxLength(20)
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

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasIndex(x => x.FlareId)
            .IsUnique();

        builder.HasIndex(x => x.BeginTime);
        builder.HasIndex(x => x.ClassType);
    }
}
