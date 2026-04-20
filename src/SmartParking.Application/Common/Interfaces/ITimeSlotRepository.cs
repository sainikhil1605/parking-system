using SmartParking.Domain.Entities;

namespace SmartParking.Application.Common.Interfaces;

public interface ITimeSlotRepository
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameExcludingIdAsync(int timeSlotId, string name, CancellationToken cancellationToken = default);
    Task<TimeSlot?> GetByIdAsync(int timeSlotId, CancellationToken cancellationToken = default);
    Task<TimeSlot?> GetByIdWithBookingsAsync(int timeSlotId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TimeSlot>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(TimeSlot timeSlot, CancellationToken cancellationToken = default);
    void Remove(TimeSlot timeSlot);
}
