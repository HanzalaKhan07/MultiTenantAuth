// Unit of Work manages all repositories
// Ensures all changes are saved together (all or nothing)

namespace MultiTenantAuth.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Domain.Entities.Tenant> TenantRepository { get; }
    IRepository<Domain.Entities.Campus> CampusRepository { get; }

    Task<int> SaveChangesAsync();
}