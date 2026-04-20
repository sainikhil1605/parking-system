using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;
using SmartParking.Infrastructure.Persistence;

namespace SmartParking.Infrastructure.Repositories;

public class SlotRepository(AppDbContext dbContext) : ISlotRepository
{
    public async Task<IReadOnlyCollection<ParkingSlot>> GetAllWithLocationAsync(int? locationId, CancellationToken cancellationToken = default)
    {
        var query = dbContext.ParkingSlots.Include(x => x.Location).AsQueryable();
        if (locationId.HasValue)
        {
            query = query.Where(x => x.LocationId == locationId.Value);
        }

        return await query.AsNoTracking().OrderBy(x => x.LocationId).ThenBy(x => x.SlotNumber).ToArrayAsync(cancellationToken);
    }

    public Task<ParkingSlot?> GetByIdWithLocationAsync(int slotId, CancellationToken cancellationToken = default) =>
        dbContext.ParkingSlots.Include(x => x.Location).FirstOrDefaultAsync(x => x.SlotId == slotId, cancellationToken);

    public async Task<IReadOnlyCollection<ParkingSlot>> GetAvailableByLocationAndVehicleAsync(int locationId, VehicleType vehicleType, CancellationToken cancellationToken = default) =>
        await dbContext.ParkingSlots
            .AsNoTracking()
            .Include(x => x.Location)
            .Where(x => x.LocationId == locationId
                        && x.VehicleType == vehicleType
                        && x.IsActive
                        && x.Status == ParkingSlotStatus.Available
                        && x.Location!.IsActive)
            .ToArrayAsync(cancellationToken);

    public Task<bool> ExistsByLocationAndSlotNumberAsync(int locationId, string slotNumber, CancellationToken cancellationToken = default) =>
        dbContext.ParkingSlots.AnyAsync(x => x.LocationId == locationId && x.SlotNumber == slotNumber, cancellationToken);

    public Task<bool> ExistsByLocationAndSlotNumberExcludingIdAsync(int slotId, int locationId, string slotNumber, CancellationToken cancellationToken = default) =>
        dbContext.ParkingSlots.AnyAsync(x => x.SlotId != slotId && x.LocationId == locationId && x.SlotNumber == slotNumber, cancellationToken);

    public Task<ParkingSlot?> GetByIdAsync(int slotId, CancellationToken cancellationToken = default) =>
        dbContext.ParkingSlots.FirstOrDefaultAsync(x => x.SlotId == slotId, cancellationToken);

    public Task AddAsync(ParkingSlot slot, CancellationToken cancellationToken = default) =>
        dbContext.ParkingSlots.AddAsync(slot, cancellationToken).AsTask();
}
