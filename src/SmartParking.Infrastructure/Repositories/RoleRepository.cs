using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;
using SmartParking.Infrastructure.Persistence;

namespace SmartParking.Infrastructure.Repositories;

public class RoleRepository(AppDbContext dbContext) : IRoleRepository
{
    public Task<bool> ExistsByNameAsync(string roleName, CancellationToken cancellationToken = default) =>
        dbContext.Roles.AnyAsync(x => x.RoleName == roleName, cancellationToken);

    public Task<bool> ExistsByNameExcludingIdAsync(int roleId, string roleName, CancellationToken cancellationToken = default) =>
        dbContext.Roles.AnyAsync(x => x.RoleId != roleId && x.RoleName == roleName, cancellationToken);

    public Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default) =>
        dbContext.Roles.FirstOrDefaultAsync(x => x.RoleName == roleName, cancellationToken);

    public Task<Role?> GetByIdAsync(int roleId, CancellationToken cancellationToken = default) =>
        dbContext.Roles.FirstOrDefaultAsync(x => x.RoleId == roleId, cancellationToken);

    public Task<Role?> GetByIdWithUsersAsync(int roleId, CancellationToken cancellationToken = default) =>
        dbContext.Roles.Include(x => x.Users).FirstOrDefaultAsync(x => x.RoleId == roleId, cancellationToken);

    public async Task<IReadOnlyCollection<Role>> GetAllWithUsersAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Roles.AsNoTracking().Include(x => x.Users).OrderBy(x => x.RoleName).ToArrayAsync(cancellationToken);

    public Task AddAsync(Role role, CancellationToken cancellationToken = default) =>
        dbContext.Roles.AddAsync(role, cancellationToken).AsTask();
}
