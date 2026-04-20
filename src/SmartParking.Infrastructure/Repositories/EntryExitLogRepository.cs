using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;
using SmartParking.Infrastructure.Persistence;

namespace SmartParking.Infrastructure.Repositories;

public class EntryExitLogRepository(AppDbContext dbContext) : IEntryExitLogRepository
{
    public Task AddAsync(EntryExitLog log, CancellationToken cancellationToken = default) =>
        dbContext.EntryExitLogs.AddAsync(log, cancellationToken).AsTask();
}
