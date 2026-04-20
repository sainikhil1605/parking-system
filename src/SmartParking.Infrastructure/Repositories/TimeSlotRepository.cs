using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;
using SmartParking.Infrastructure.Persistence;

namespace SmartParking.Infrastructure.Repositories;

public class TimeSlotRepository(AppDbContext dbContext) : ITimeSlotRepository
{
    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default) =>
        dbContext.TimeSlots.AnyAsync(x => x.Name == name, cancellationToken);

    public Task<bool> ExistsByNameExcludingIdAsync(int timeSlotId, string name, CancellationToken cancellationToken = default) =>
        dbContext.TimeSlots.AnyAsync(x => x.TimeSlotId != timeSlotId && x.Name == name, cancellationToken);

    public Task<TimeSlot?> GetByIdAsync(int timeSlotId, CancellationToken cancellationToken = default) =>
        dbContext.TimeSlots.FirstOrDefaultAsync(x => x.TimeSlotId == timeSlotId, cancellationToken);

    public Task<TimeSlot?> GetByIdWithBookingsAsync(int timeSlotId, CancellationToken cancellationToken = default) =>
        dbContext.TimeSlots.Include(x => x.Bookings).FirstOrDefaultAsync(x => x.TimeSlotId == timeSlotId, cancellationToken);

    public async Task<IReadOnlyCollection<TimeSlot>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.TimeSlots.AsNoTracking().OrderBy(x => x.StartTime).ToArrayAsync(cancellationToken);

    public Task AddAsync(TimeSlot timeSlot, CancellationToken cancellationToken = default) =>
        dbContext.TimeSlots.AddAsync(timeSlot, cancellationToken).AsTask();

    public void Remove(TimeSlot timeSlot) => dbContext.TimeSlots.Remove(timeSlot);
}
