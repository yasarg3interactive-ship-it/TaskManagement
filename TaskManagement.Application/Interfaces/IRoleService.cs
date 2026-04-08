using TaskManagement.Application.DTOs.Role;

namespace TaskManagement.Application.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleDto>> GetAllRolesAsync();
    Task<RoleDto> CreateRoleAsync(CreateRoleDto dto);
    Task DeleteRoleAsync(int id);
}
