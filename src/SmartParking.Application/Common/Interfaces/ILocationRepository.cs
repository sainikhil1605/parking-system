using SmartParking.Domain.Entities;

namespace SmartParking.Application.Common.Interfaces;

public interface ILocationRepository
{
    Task<IReadOnlyCollection<ParkingLocation>> GetActiveWithSlotsAsync(string? city, CancellationToken cancellationToken = default);
    Task<ParkingLocation?> GetByIdWithSlotsAsync(int locationId, CancellationToken cancellationToken = default);
    Task<ParkingLocation?> GetByIdAsync(int locationId, CancellationToken cancellationToken = default);
    Task<ParkingLocation?> GetActiveByIdAsync(int locationId, CancellationToken cancellationToken = default);
    Task AddAsync(ParkingLocation location, CancellationToken cancellationToken = default);
}
