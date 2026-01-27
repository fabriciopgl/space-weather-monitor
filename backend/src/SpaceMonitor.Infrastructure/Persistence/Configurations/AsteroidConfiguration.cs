using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceMonitor.Application.Features.AsteroidWatch.Domain;

namespace SpaceMonitor.Infrastructure.Persistence.Configurations;

public class AsteroidConfiguration : IEntityTypeConfiguration<Asteroid>
{
    public void Configure(EntityTypeBuilder<Asteroid> builder)
    {
        builder.ToTable("asteroids");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.NeoReferenceId)
            .HasColumnName("neo_reference_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.EstimatedDiameterMinKm)
            .HasColumnName("estimated_diameter_min_km")
            .IsRequired();

        builder.Property(x => x.EstimatedDiameterMaxKm)
            .HasColumnName("estimated_diameter_max_km")
            .IsRequired();

        builder.Property(x => x.IsPotentiallyHazardous)
            .HasColumnName("is_potentially_hazardous")
            .IsRequired();

        builder.Property(x => x.IsSentryObject)
            .HasColumnName("is_sentry_object")
            .IsRequired();

        builder.Property(x => x.NasaJplUrl)
            .HasColumnName("nasa_jpl_url")
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasIndex(x => x.NeoReferenceId)
            .IsUnique();

        builder.HasIndex(x => x.IsPotentiallyHazardous);

        builder.HasMany(x => x.CloseApproaches)
            .WithOne(x => x.Asteroid)
            .HasForeignKey(x => x.AsteroidId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
