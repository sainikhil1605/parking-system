using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.Common.Interfaces;

public interface ISlotRepository
{
    Task<IReadOnlyCollection<ParkingSlot>> GetAllWithLocationAsync(int? locationId, CancellationToken cancellationToken = default);
    Task<ParkingSlot?> GetByIdWithLocationAsync(int slotId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ParkingSlot>> GetAvailableByLocationAndVehicleAsync(int locationId, VehicleType vehicleType, CancellationToken cancellationToken = default);
    Task<bool> ExistsByLocationAndSlotNumberAsync(int locationId, string slotNumber, CancellationToken cancellationToken = default);
    Task<bool> ExistsByLocationAndSlotNumberExcludingIdAsync(int slotId, int locationId, string slotNumber, CancellationToken cancellationToken = default);
    Task<ParkingSlot?> GetByIdAsync(int slotId, CancellationToken cancellationToken = default);
    Task AddAsync(ParkingSlot slot, CancellationToken cancellationToken = default);
}
