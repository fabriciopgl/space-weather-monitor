using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SpaceMonitor.Application.Features.AstronomyGallery.Domain;
using SpaceMonitor.Application.Features.AsteroidWatch.Domain;
using SpaceMonitor.Application.Features.SpaceWeather.Domain;
using SpaceMonitor.Application.Features.UserProfile.Domain;

namespace SpaceMonitor.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<AstronomyPicture> AstronomyPictures { get; }
    DbSet<Asteroid> Asteroids { get; }
    DbSet<CloseApproach> CloseApproaches { get; }
    DbSet<SolarFlare> SolarFlares { get; }
    DbSet<CoronalMassEjection> CoronalMassEjections { get; }
    DbSet<User> Users { get; }
    DbSet<SavedLocation> SavedLocations { get; }

    ChangeTracker ChangeTracker { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}