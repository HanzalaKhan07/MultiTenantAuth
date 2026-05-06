// Generic interface for all CRUD operations
// Every entity will use this for basic operations

namespace MultiTenantAuth.Application.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id); // Soft delete
    Task<bool> ExistsAsync(Guid id);
}