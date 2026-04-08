using AutoMapper;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITenantProvider _tenantProvider;

    public TaskService(IUnitOfWork unitOfWork, IMapper mapper, ITenantProvider tenantProvider)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tenantProvider = tenantProvider;
    }

    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
    {
        IEnumerable<TaskEntity> tasks;
        
        if (_tenantProvider.Role == "User")
        {
            tasks = await _unitOfWork.Repository<TaskEntity>().FindAsync(t => t.AssignedToId == _tenantProvider.UserId);
        }
        else
        {
            // Admin and Manager see only their company's tasks (filtered by global query filter)
            tasks = await _unitOfWork.Repository<TaskEntity>().GetAllAsync();
        }

        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }

    public async Task<TaskDto?> GetTaskByIdAsync(int id)
    {
        var task = await _unitOfWork.Repository<TaskEntity>().GetByIdAsync(id);
        
        if (task == null) return null;

        // Check tenant isolation
        if (task.CompanyId != _tenantProvider.CompanyId)
        {
            throw new UnauthorizedAccessException("You can only view tasks within your company.");
        }

        if (_tenantProvider.Role == "User" && task.AssignedToId != _tenantProvider.UserId)
        {
            throw new UnauthorizedAccessException("You can only view your assigned tasks.");
        }

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto)
    {
        // Validate AssignedTo user belongs to same company
        if (dto.AssignedToId.HasValue)
        {
            var assignedUser = await _unitOfWork.Repository<User>().GetByIdAsync(dto.AssignedToId.Value);
            if (assignedUser == null || assignedUser.CompanyId != _tenantProvider.CompanyId)
            {
                throw new Exception("Invalid assignment: User does not belong to your company.");
            }
        }

        var task = _mapper.Map<TaskEntity>(dto);
        task.CompanyId = _tenantProvider.CompanyId;
        task.CreatedById = _tenantProvider.UserId;
        task.CreatedAt = DateTime.UtcNow;
        task.Status = TaskState.Pending;

        await _unitOfWork.Repository<TaskEntity>().AddAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<TaskDto> UpdateTaskAsync(int id, UpdateTaskDto dto)
    {
        var task = await _unitOfWork.Repository<TaskEntity>().GetByIdAsync(id);
        if (task == null) throw new Exception("Task not found");

        // Check tenant isolation
        if (task.CompanyId != _tenantProvider.CompanyId)
        {
            throw new UnauthorizedAccessException("You can only update tasks within your company.");
        }

        if (_tenantProvider.Role == "User" && task.AssignedToId != _tenantProvider.UserId)
        {
            throw new UnauthorizedAccessException("You can only update your assigned tasks.");
        }

        // Validate AssignedTo user belongs to same company
        if (dto.AssignedToId.HasValue)
        {
            var assignedUser = await _unitOfWork.Repository<User>().GetByIdAsync(dto.AssignedToId.Value);
            if (assignedUser == null || assignedUser.CompanyId != _tenantProvider.CompanyId)
            {
                throw new Exception("Invalid assignment: User does not belong to your company.");
            }
        }

        _mapper.Map(dto, task);
        _unitOfWork.Repository<TaskEntity>().Update(task);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TaskDto>(task);
    }

    public async Task DeleteTaskAsync(int id)
    {
        if (_tenantProvider.Role != "Admin")
        {
            throw new UnauthorizedAccessException("Only admins can delete tasks.");
        }

        var task = await _unitOfWork.Repository<TaskEntity>().GetByIdAsync(id);
        if (task == null) throw new Exception("Task not found");

        // Check tenant isolation
        if (task.CompanyId != _tenantProvider.CompanyId)
        {
            throw new UnauthorizedAccessException("You can only delete tasks within your company.");
        }

        // Soft delete - mark as deleted
        task.IsDeleted = true;
        task.DeletedAt = DateTime.UtcNow;
        task.DeletedBy = _tenantProvider.UserId.ToString();

        _unitOfWork.Repository<TaskEntity>().Update(task);
        await _unitOfWork.SaveChangesAsync();
    }
}
