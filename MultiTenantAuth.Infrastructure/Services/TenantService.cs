using MultiTenantAuth.Application.DTOs.Tenant;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Domain.Entities;

namespace MultiTenantAuth.Infrastructure.Services;

public class TenantService : ITenantService
{
    private readonly IUnitOfWork _unitOfWork;

    public TenantService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<TenantResponseDto>> GetAllAsync()
    {
        var tenants = await _unitOfWork.TenantRepository.GetAllAsync();
        return tenants.Select(t => new TenantResponseDto
        {
            Id = t.Id,
            Name = t.Name,
            Description = t.Description,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt
        });
    }

    public async Task<TenantResponseDto> GetByIdAsync(Guid id)
    {
        var tenant = await _unitOfWork.TenantRepository.GetByIdAsync(id);
        if (tenant == null)
            throw new Exception($"Tenant not found");

        return new TenantResponseDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Description = tenant.Description,
            IsActive = tenant.IsActive,
            CreatedAt = tenant.CreatedAt
        };
    }

    public async Task<TenantResponseDto> CreateAsync(CreateTenantRequest request)
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.TenantRepository.AddAsync(tenant);
        await _unitOfWork.SaveChangesAsync();

        return new TenantResponseDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Description = tenant.Description,
            IsActive = tenant.IsActive,
            CreatedAt = tenant.CreatedAt
        };
    }

    public async Task<TenantResponseDto> UpdateAsync(Guid id, CreateTenantRequest request)
    {
        var tenant = await _unitOfWork.TenantRepository.GetByIdAsync(id);
        if (tenant == null)
            throw new Exception("Tenant not found");

        tenant.Name = request.Name;
        tenant.Description = request.Description;
        tenant.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.TenantRepository.UpdateAsync(tenant);
        await _unitOfWork.SaveChangesAsync();

        return new TenantResponseDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Description = tenant.Description,
            IsActive = tenant.IsActive,
            CreatedAt = tenant.CreatedAt
        };
    }

    public async Task DeleteAsync(Guid id)
    {
        await _unitOfWork.TenantRepository.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }
}