using SmartParking.Domain.Entities;

namespace SmartParking.Application.Common.Interfaces;

public interface IRoleRepository
{
    Task<bool> ExistsByNameAsync(string roleName, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameExcludingIdAsync(int roleId, string roleName, CancellationToken cancellationToken = default);
    Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default);
    Task<Role?> GetByIdAsync(int roleId, CancellationToken cancellationToken = default);
    Task<Role?> GetByIdWithUsersAsync(int roleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Role>> GetAllWithUsersAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Role role, CancellationToken cancellationToken = default);
}
