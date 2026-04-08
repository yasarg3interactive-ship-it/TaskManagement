using AutoMapper;
using TaskManagement.Application.DTOs.Role;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services;

public class RoleService : IRoleService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITenantProvider _tenantProvider;

    public RoleService(IUnitOfWork unitOfWork, IMapper mapper, ITenantProvider tenantProvider)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tenantProvider = tenantProvider;
    }

    public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
    {
        // Filter by company - tenant isolation (already handled by global query filter)
        var roles = await _unitOfWork.Repository<Role>().GetAllAsync();
        return _mapper.Map<IEnumerable<RoleDto>>(roles);
    }

    public async Task<RoleDto> CreateRoleAsync(CreateRoleDto dto)
    {
        // Validate role name
        var existingRoles = await _unitOfWork.Repository<Role>().FindAsync(r => r.Name == dto.Name && r.CompanyId == _tenantProvider.CompanyId);
        if (existingRoles.Any())
        {
            throw new Exception("Role with this name already exists in your company.");
        }

        var role = new Role
        {
            Name = dto.Name,
            CompanyId = _tenantProvider.CompanyId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Repository<Role>().AddAsync(role);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<RoleDto>(role);
    }

    public async Task DeleteRoleAsync(int id)
    {
        var role = await _unitOfWork.Repository<Role>().GetByIdAsync(id);
        
        if (role == null || role.CompanyId != _tenantProvider.CompanyId)
        {
            throw new Exception("Role not found.");
        }

        // Check if role is being used by any users
        var users = await _unitOfWork.Repository<User>().FindAsync(u => u.RoleId == id);
        if (users.Any())
        {
            throw new Exception("Cannot delete role: Role is assigned to one or more users.");
        }

        // Soft delete - mark as deleted
        role.IsDeleted = true;
        role.DeletedAt = DateTime.UtcNow;
        role.DeletedBy = _tenantProvider.UserId.ToString();

        _unitOfWork.Repository<Role>().Update(role);
        await _unitOfWork.SaveChangesAsync();
    }
}
