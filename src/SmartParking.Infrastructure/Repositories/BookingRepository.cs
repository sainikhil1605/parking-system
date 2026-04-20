using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;
using SmartParking.Infrastructure.Persistence;

namespace SmartParking.Infrastructure.Repositories;

public class BookingRepository(AppDbContext dbContext) : IBookingRepository
{
    public Task<bool> HasConflictAsync(int slotId, DateOnly bookingDate, int timeSlotId, CancellationToken cancellationToken = default) =>
        dbContext.Bookings.AnyAsync(
            x => x.SlotId == slotId
                 && x.BookingDate == bookingDate
                 && x.TimeSlotId == timeSlotId
                 && x.Status != BookingStatus.Cancelled
                 && x.Status != BookingStatus.Expired,
            cancellationToken);

    public async Task<IReadOnlyCollection<int>> GetBookedSlotIdsAsync(DateOnly bookingDate, int timeSlotId, CancellationToken cancellationToken = default) =>
        await dbContext.Bookings
            .AsNoTracking()
            .Where(x => x.BookingDate == bookingDate
                        && x.TimeSlotId == timeSlotId
                        && x.Status != BookingStatus.Cancelled
                        && x.Status != BookingStatus.Expired)
            .Select(x => x.SlotId)
            .ToArrayAsync(cancellationToken);

    public Task AddAsync(Booking booking, CancellationToken cancellationToken = default) =>
        dbContext.Bookings.AddAsync(booking, cancellationToken).AsTask();

    public Task<Booking> GetDetailedByIdAsync(int bookingId, CancellationToken cancellationToken = default) =>
        dbContext.Bookings
            .AsNoTracking()
            .Include(x => x.Slot!).ThenInclude(x => x.Location)
            .Include(x => x.TimeSlot)
            .FirstAsync(x => x.BookingId == bookingId, cancellationToken);

    public Task<Booking?> GetDetailedByIdOrDefaultAsync(int bookingId, CancellationToken cancellationToken = default) =>
        dbContext.Bookings
            .AsNoTracking()
            .Include(x => x.Slot!).ThenInclude(x => x.Location)
            .Include(x => x.TimeSlot)
            .FirstOrDefaultAsync(x => x.BookingId == bookingId, cancellationToken);

    public Task<Booking?> GetDetailedForUserAsync(int bookingId, int userId, CancellationToken cancellationToken = default) =>
        dbContext.Bookings
            .AsNoTracking()
            .Include(x => x.Slot!).ThenInclude(x => x.Location)
            .Include(x => x.TimeSlot)
            .FirstOrDefaultAsync(x => x.BookingId == bookingId && x.UserId == userId, cancellationToken);

    public async Task<IReadOnlyCollection<Booking>> GetAllDetailedAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Bookings
            .AsNoTracking()
            .Include(x => x.Slot!).ThenInclude(x => x.Location)
            .Include(x => x.TimeSlot)
            .OrderByDescending(x => x.CreatedAt)
            .ToArrayAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Booking>> GetAllDetailedForUserAsync(int userId, CancellationToken cancellationToken = default) =>
        await dbContext.Bookings
            .AsNoTracking()
            .Include(x => x.Slot!).ThenInclude(x => x.Location)
            .Include(x => x.TimeSlot)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToArrayAsync(cancellationToken);

    public Task<Booking?> GetWithPaymentAsync(int bookingId, CancellationToken cancellationToken = default) =>
        dbContext.Bookings.Include(x => x.Payment).FirstOrDefaultAsync(x => x.BookingId == bookingId, cancellationToken);

    public Task<Booking?> GetWithEntryExitAsync(int bookingId, CancellationToken cancellationToken = default) =>
        dbContext.Bookings.Include(x => x.EntryExitLog).FirstOrDefaultAsync(x => x.BookingId == bookingId, cancellationToken);

    public Task<Booking?> GetWithEntryExitAndTimeSlotAsync(int bookingId, CancellationToken cancellationToken = default) =>
        dbContext.Bookings.Include(x => x.EntryExitLog).Include(x => x.TimeSlot).FirstOrDefaultAsync(x => x.BookingId == bookingId, cancellationToken);
}
