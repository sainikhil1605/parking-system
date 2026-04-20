using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;
using SmartParking.Infrastructure.Persistence;

namespace SmartParking.Infrastructure.Repositories;

public class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken);

    public Task<User?> GetByEmailWithRoleAsync(string email, CancellationToken cancellationToken = default) =>
        dbContext.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    public Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default) =>
        dbContext.Users.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public Task<User?> GetByIdWithRoleAsync(int userId, CancellationToken cancellationToken = default) =>
        dbContext.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public async Task<IReadOnlyCollection<User>> GetAllWithRoleAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Users.AsNoTracking().Include(x => x.Role).OrderBy(x => x.FullName).ToArrayAsync(cancellationToken);

    public Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        dbContext.Users.AddAsync(user, cancellationToken).AsTask();
}
