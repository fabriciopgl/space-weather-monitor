using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceMonitor.Application.Features.AstronomyGallery.Domain;

namespace SpaceMonitor.Infrastructure.Persistence.Configurations;

public class AstronomyPictureConfiguration : IEntityTypeConfiguration<AstronomyPicture>
{
    public void Configure(EntityTypeBuilder<AstronomyPicture> builder)
    {
        builder.ToTable("astronomy_pictures");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.Date)
            .HasColumnName("date")
            .IsRequired();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Explanation)
            .HasColumnName("explanation")
            .IsRequired();

        builder.Property(x => x.Url)
            .HasColumnName("url")
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(x => x.HdUrl)
            .HasColumnName("hd_url")
            .HasMaxLength(2000);

        builder.Property(x => x.MediaType)
            .HasColumnName("media_type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Copyright)
            .HasColumnName("copyright")
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasIndex(x => x.Date)
            .IsUnique();
    }
}
