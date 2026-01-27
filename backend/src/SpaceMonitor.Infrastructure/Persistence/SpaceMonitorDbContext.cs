using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.AstronomyGallery.Domain;
using SpaceMonitor.Application.Features.AsteroidWatch.Domain;
using SpaceMonitor.Application.Features.SpaceWeather.Domain;
using SpaceMonitor.Application.Features.UserProfile.Domain;
using SpaceMonitor.Core.Abstractions;
using SpaceMonitor.Core.Primitives;

namespace SpaceMonitor.Infrastructure.Persistence;

public class SpaceMonitorDbContext(DbContextOptions<SpaceMonitorDbContext> options, IDateTimeProvider dateTimeProvider) : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Asteroid> Asteroids => Set<Asteroid>();
    public DbSet<SolarFlare> SolarFlares => Set<SolarFlare>();
    public DbSet<SavedLocation> SavedLocations => Set<SavedLocation>();
    public DbSet<CloseApproach> CloseApproaches => Set<CloseApproach>();
    public DbSet<AstronomyPicture> AstronomyPictures => Set<AstronomyPicture>();
    public DbSet<CoronalMassEjection> CoronalMassEjections => Set<CoronalMassEjection>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SpaceMonitorDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = dateTimeProvider.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = dateTimeProvider.UtcNow;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
