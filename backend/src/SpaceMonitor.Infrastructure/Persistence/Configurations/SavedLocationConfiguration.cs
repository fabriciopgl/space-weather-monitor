using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceMonitor.Application.Features.UserProfile.Domain;

namespace SpaceMonitor.Infrastructure.Persistence.Configurations;

public class SavedLocationConfiguration : IEntityTypeConfiguration<SavedLocation>
{
    public void Configure(EntityTypeBuilder<SavedLocation> builder)
    {
        builder.ToTable("saved_locations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Latitude)
            .HasColumnName("latitude")
            .IsRequired();

        builder.Property(x => x.Longitude)
            .HasColumnName("longitude")
            .IsRequired();

        builder.Property(x => x.Altitude)
            .HasColumnName("altitude");

        builder.HasIndex(x => x.UserId);
    }
}
