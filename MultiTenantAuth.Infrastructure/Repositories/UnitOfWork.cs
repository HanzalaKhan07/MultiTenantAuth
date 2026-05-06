// Manages all repositories
// SaveChangesAsync commits everything to database at once

using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Infrastructure.Data;

namespace MultiTenantAuth.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IRepository<Domain.Entities.Tenant> _tenantRepository;
    private IRepository<Domain.Entities.Campus> _campusRepository;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IRepository<Domain.Entities.Tenant> TenantRepository
    {
        get { return _tenantRepository ??= new Repository<Domain.Entities.Tenant>(_context); }
    }

    public IRepository<Domain.Entities.Campus> CampusRepository
    {
        get { return _campusRepository ??= new Repository<Domain.Entities.Campus>(_context); }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context?.Dispose();
    }
}