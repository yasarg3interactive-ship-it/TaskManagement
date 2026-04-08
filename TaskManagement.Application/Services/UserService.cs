using AutoMapper;
using TaskManagement.Application.DTOs.User;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITenantProvider _tenantProvider;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper, ITenantProvider tenantProvider, IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tenantProvider = tenantProvider;
        _passwordHasher = passwordHasher;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        // Filter by company - tenant isolation
        var users = await _unitOfWork.Repository<User>().FindAsync(u => u.CompanyId == _tenantProvider.CompanyId);
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _unitOfWork.Repository<User>().GetByIdAsync(id);
        
        if (user == null || user.CompanyId != _tenantProvider.CompanyId)
        {
            return null;
        }

        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        // Validate role belongs to same company
        var role = await _unitOfWork.Repository<Role>().GetByIdAsync(dto.RoleId);
        if (role == null || role.CompanyId != _tenantProvider.CompanyId)
        {
            throw new Exception("Invalid role: Role does not belong to your company.");
        }

        // Check if email already exists
        var existingUsers = await _unitOfWork.Repository<User>().FindAsync(u => u.Email == dto.Email);
        if (existingUsers.Any())
        {
            throw new Exception("Email already exists.");
        }

        var user = _mapper.Map<User>(dto);
        user.CompanyId = _tenantProvider.CompanyId;
        user.PasswordHash = _passwordHasher.HashPassword(dto.Password);
        user.IsActive = true;
        user.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<User>().AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto dto)
    {
        var user = await _unitOfWork.Repository<User>().GetByIdAsync(id);
        
        if (user == null || user.CompanyId != _tenantProvider.CompanyId)
        {
            throw new Exception("User not found.");
        }

        // Validate role if provided
        if (dto.RoleId.HasValue)
        {
            var role = await _unitOfWork.Repository<Role>().GetByIdAsync(dto.RoleId.Value);
            if (role == null || role.CompanyId != _tenantProvider.CompanyId)
            {
                throw new Exception("Invalid role: Role does not belong to your company.");
            }
            user.RoleId = dto.RoleId.Value;
        }

        if (!string.IsNullOrEmpty(dto.Name))
            user.Name = dto.Name;

        if (!string.IsNullOrEmpty(dto.Email))
        {
            // Check if email already exists
            var existingUsers = await _unitOfWork.Repository<User>().FindAsync(u => u.Email == dto.Email && u.Id != id);
            if (existingUsers.Any())
            {
                throw new Exception("Email already exists.");
            }
            user.Email = dto.Email;
        }

        if (!string.IsNullOrEmpty(dto.Password))
        {
            user.PasswordHash = _passwordHasher.HashPassword(dto.Password);
        }

        user.IsActive = dto.IsActive;

        _unitOfWork.Repository<User>().Update(user);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UserDto>(user);
    }

    public async Task DeleteUserAsync(int id)
    {
        var user = await _unitOfWork.Repository<User>().GetByIdAsync(id);
        
        if (user == null || user.CompanyId != _tenantProvider.CompanyId)
        {
            throw new Exception("User not found.");
        }

        // Prevent self-deletion
        if (user.Id == _tenantProvider.UserId)
        {
            throw new Exception("You cannot delete your own account.");
        }

        // Soft delete - mark as deleted
        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        user.DeletedBy = _tenantProvider.UserId.ToString();

        _unitOfWork.Repository<User>().Update(user);
        await _unitOfWork.SaveChangesAsync();
    }
}
