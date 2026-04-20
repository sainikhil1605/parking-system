using SmartParking.Domain.Entities;

namespace SmartParking.Application.Common.Interfaces;

public interface IEntryExitLogRepository
{
    Task AddAsync(EntryExitLog log, CancellationToken cancellationToken = default);
}
