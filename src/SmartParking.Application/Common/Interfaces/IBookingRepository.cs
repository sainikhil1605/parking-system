using SmartParking.Domain.Entities;

namespace SmartParking.Application.Common.Interfaces;

public interface IBookingRepository
{
    Task<bool> HasConflictAsync(int slotId, DateOnly bookingDate, int timeSlotId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<int>> GetBookedSlotIdsAsync(DateOnly bookingDate, int timeSlotId, CancellationToken cancellationToken = default);
    Task AddAsync(Booking booking, CancellationToken cancellationToken = default);
    Task<Booking> GetDetailedByIdAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<Booking?> GetDetailedByIdOrDefaultAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<Booking?> GetDetailedForUserAsync(int bookingId, int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Booking>> GetAllDetailedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Booking>> GetAllDetailedForUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<Booking?> GetWithPaymentAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<Booking?> GetWithEntryExitAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<Booking?> GetWithEntryExitAndTimeSlotAsync(int bookingId, CancellationToken cancellationToken = default);
}
