using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;
using SmartParking.Infrastructure.Persistence;

namespace SmartParking.Infrastructure.Repositories;

public class LocationRepository(AppDbContext dbContext) : ILocationRepository
{
    public async Task<IReadOnlyCollection<ParkingLocation>> GetActiveWithSlotsAsync(string? city, CancellationToken cancellationToken = default)
    {
        var query = dbContext.ParkingLocations
            .AsNoTracking()
            .Include(x => x.ParkingSlots)
            .Where(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(x => x.City == city);
        }

        return await query.OrderBy(x => x.Name).ToArrayAsync(cancellationToken);
    }

    public Task<ParkingLocation?> GetByIdWithSlotsAsync(int locationId, CancellationToken cancellationToken = default) =>
        dbContext.ParkingLocations.Include(x => x.ParkingSlots).FirstOrDefaultAsync(x => x.LocationId == locationId, cancellationToken);

    public Task<ParkingLocation?> GetByIdAsync(int locationId, CancellationToken cancellationToken = default) =>
        dbContext.ParkingLocations.FirstOrDefaultAsync(x => x.LocationId == locationId, cancellationToken);

    public Task<ParkingLocation?> GetActiveByIdAsync(int locationId, CancellationToken cancellationToken = default) =>
        dbContext.ParkingLocations.AsNoTracking().FirstOrDefaultAsync(x => x.LocationId == locationId && x.IsActive, cancellationToken);

    public Task AddAsync(ParkingLocation location, CancellationToken cancellationToken = default) =>
        dbContext.ParkingLocations.AddAsync(location, cancellationToken).AsTask();
}
