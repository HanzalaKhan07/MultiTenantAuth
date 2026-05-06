using MultiTenantAuth.Application.DTOs.Campus;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Domain.Entities;

namespace MultiTenantAuth.Infrastructure.Services;

public class CampusService : ICampusService
{
    private readonly IUnitOfWork _unitOfWork;

    public CampusService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<CampusResponseDto>> GetAllAsync(Guid tenantId)
    {
        var campuses = await _unitOfWork.CampusRepository.GetAllAsync();

        var tenantCampuses = campuses.Where(c => c.TenantId == tenantId);

        return tenantCampuses.Select(c => new CampusResponseDto
        {
            Id = c.Id,
            TenantId = c.TenantId,
            Name = c.Name,
            Location = c.Location,
            PhoneNumber = c.PhoneNumber,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt
        });
    }

    public async Task<CampusResponseDto> GetByIdAsync(Guid id, Guid tenantId)
    {
        var campus = await _unitOfWork.CampusRepository.GetByIdAsync(id);

        if (campus == null)
            throw new Exception($"Campus not found");

        if (campus.TenantId != tenantId)
            throw new Exception("Access denied: Campus does not belong to your tenant");

        return new CampusResponseDto
        {
            Id = campus.Id,
            TenantId = campus.TenantId,
            Name = campus.Name,
            Location = campus.Location,
            PhoneNumber = campus.PhoneNumber,
            IsActive = campus.IsActive,
            CreatedAt = campus.CreatedAt
        };
    }

    public async Task<CampusResponseDto> CreateAsync(Guid tenantId, CreateCampusRequest request)
    {
        var tenant = await _unitOfWork.TenantRepository.GetByIdAsync(tenantId);
        if (tenant == null)
            throw new Exception($"Tenant not found");

        var campus = new Campus
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = request.Name,
            Location = request.Location,
            PhoneNumber = request.PhoneNumber,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.CampusRepository.AddAsync(campus);
        await _unitOfWork.SaveChangesAsync();

        return new CampusResponseDto
        {
            Id = campus.Id,
            TenantId = campus.TenantId,
            Name = campus.Name,
            Location = campus.Location,
            PhoneNumber = campus.PhoneNumber,
            IsActive = campus.IsActive,
            CreatedAt = campus.CreatedAt
        };
    }

    public async Task<CampusResponseDto> UpdateAsync(Guid id, Guid tenantId, CreateCampusRequest request)
    {
        var campus = await _unitOfWork.CampusRepository.GetByIdAsync(id);
        if (campus == null)
            throw new Exception($"Campus not found");

        if (campus.TenantId != tenantId)
            throw new Exception("Access denied: Campus does not belong to your tenant");

        campus.Name = request.Name;
        campus.Location = request.Location;
        campus.PhoneNumber = request.PhoneNumber;
        campus.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.CampusRepository.UpdateAsync(campus);
        await _unitOfWork.SaveChangesAsync();

        return new CampusResponseDto
        {
            Id = campus.Id,
            TenantId = campus.TenantId,
            Name = campus.Name,
            Location = campus.Location,
            PhoneNumber = campus.PhoneNumber,
            IsActive = campus.IsActive,
            CreatedAt = campus.CreatedAt
        };
    }

    public async Task DeleteAsync(Guid id, Guid tenantId)
    {
        var campus = await _unitOfWork.CampusRepository.GetByIdAsync(id);
        if (campus == null)
            throw new Exception($"Campus not found");

        if (campus.TenantId != tenantId)
            throw new Exception("Access denied: Campus does not belong to your tenant");

        await _unitOfWork.CampusRepository.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }
}