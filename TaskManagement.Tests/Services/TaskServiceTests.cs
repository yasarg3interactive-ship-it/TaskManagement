using FluentAssertions;
using Moq;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Tests.Fixtures;

namespace TaskManagement.Tests.Services;

public class TaskServiceTests : IClassFixture<TestFixture>
{
    private readonly TestFixture _fixture;
    private readonly TaskService _taskService;

    public TaskServiceTests(TestFixture fixture)
    {
        _fixture = fixture;
        _taskService = new TaskService(
            _fixture.MockUnitOfWork.Object,
            _fixture.Mapper,
            _fixture.MockTenantProvider.Object
        );
    }

    [Fact]
    public async Task GetAllTasksAsync_Admin_ReturnsAllCompanyTasks()
    {
        // Arrange
        _fixture.SetupUserTenant(1, 1, "Admin");
        var tasks = new List<TaskEntity>
        {
            _fixture.CreateTestTask(1, 1, 1),
            _fixture.CreateTestTask(2, 1, 1)
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _taskService.GetAllTasksAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllTasksAsync_User_ReturnsOnlyAssignedTasks()
    {
        // Arrange
        _fixture.SetupUserTenant(1, 1, "User");
        var tasks = new List<TaskEntity>
        {
            _fixture.CreateTestTask(1, 1, 2, 1),
            _fixture.CreateTestTask(2, 1, 2, 1)
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<TaskEntity, bool>>>()))
            .ReturnsAsync(tasks);

        // Act
        var result = await _taskService.GetAllTasksAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ExistingTask_ReturnsTask()
    {
        // Arrange
        var task = _fixture.CreateTestTask(1, 1, 1);
        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().GetByIdAsync(1))
            .ReturnsAsync(task);

        // Act
        var result = await _taskService.GetTaskByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Title.Should().Be("Test Task");
    }

    [Fact]
    public async Task GetTaskByIdAsync_TaskNotFound_ReturnsNull()
    {
        // Arrange
        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().GetByIdAsync(999))
            .ReturnsAsync((TaskEntity?)null);

        // Act
        var result = await _taskService.GetTaskByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetTaskByIdAsync_UserAccessingOtherCompanyTask_ThrowsUnauthorized()
    {
        // Arrange
        _fixture.SetupUserTenant(1, 1, "Admin");
        var task = _fixture.CreateTestTask(1, 2, 2); // Different company

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().GetByIdAsync(1))
            .ReturnsAsync(task);

        // Act & Assert
        await _taskService.Invoking(x => x.GetTaskByIdAsync(1))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("You can only view tasks within your company.");
    }

    [Fact]
    public async Task GetTaskByIdAsync_UserAccessingOtherUserTask_ThrowsUnauthorized()
    {
        // Arrange
        _fixture.SetupUserTenant(1, 1, "User");
        var task = _fixture.CreateTestTask(1, 1, 2, 2); // Assigned to user 2

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().GetByIdAsync(1))
            .ReturnsAsync(task);

        // Act & Assert
        await _taskService.Invoking(x => x.GetTaskByIdAsync(1))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("You can only view your assigned tasks.");
    }

    [Fact]
    public async Task CreateTaskAsync_ValidTask_CreatesSuccessfully()
    {
        // Arrange
        var createDto = new CreateTaskDto
        {
            Title = "New Task",
            Description = "Task Description",
            AssignedToId = 2
        };

        var assignedUser = _fixture.CreateTestUser(2, 1);
        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().GetByIdAsync(2))
            .ReturnsAsync(assignedUser);

        // Act
        var result = await _taskService.CreateTaskAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("New Task");

        _fixture.MockUnitOfWork.Verify(
            x => x.Repository<TaskEntity>().AddAsync(It.IsAny<TaskEntity>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateTaskAsync_AssignedToDifferentCompany_ThrowsException()
    {
        // Arrange
        var createDto = new CreateTaskDto
        {
            Title = "New Task",
            Description = "Task Description",
            AssignedToId = 2
        };

        var assignedUser = _fixture.CreateTestUser(2, 2); // Different company
        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().GetByIdAsync(2))
            .ReturnsAsync(assignedUser);

        // Act & Assert
        await _taskService.Invoking(x => x.CreateTaskAsync(createDto))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Invalid assignment: User does not belong to your company.");
    }

    [Fact]
    public async Task UpdateTaskAsync_ValidUpdate_UpdatesSuccessfully()
    {
        // Arrange
        var task = _fixture.CreateTestTask(1, 1, 1, 1); // Assign to current user
        var updateDto = new UpdateTaskDto
        {
            Title = "Updated Title",
            Description = "Updated Description",
            Status = TaskState.InProgress
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().GetByIdAsync(1))
            .ReturnsAsync(task);

        // Act
        var result = await _taskService.UpdateTaskAsync(1, updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Updated Title");
    }

    [Fact]
    public async Task UpdateTaskAsync_UserUpdatingOtherUserTask_ThrowsUnauthorized()
    {
        // Arrange
        _fixture.SetupUserTenant(1, 1, "User");
        var task = _fixture.CreateTestTask(1, 1, 2, 2); // Assigned to user 2

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().GetByIdAsync(1))
            .ReturnsAsync(task);

        var updateDto = new UpdateTaskDto
        {
            Title = "Updated Title"
        };

        // Act & Assert
        await _taskService.Invoking(x => x.UpdateTaskAsync(1, updateDto))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("You can only update your assigned tasks.");
    }

    [Fact]
    public async Task DeleteTaskAsync_AdminDeletesTask_SoftDeletes()
    {
        // Arrange
        _fixture.SetupUserTenant(1, 1, "Admin");
        var task = _fixture.CreateTestTask(1, 1, 1);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().GetByIdAsync(1))
            .ReturnsAsync(task);

        // Act
        await _taskService.DeleteTaskAsync(1);

        // Assert - Verify soft delete properties are set
        task.IsDeleted.Should().BeTrue();
        task.DeletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        task.DeletedBy.Should().Be("1");

        // Verify Update was called instead of Remove
        _fixture.MockUnitOfWork.Verify(
            x => x.Repository<TaskEntity>().Update(task),
            Times.Once);
    }

    [Fact]
    public async Task DeleteTaskAsync_NonAdmin_ThrowsUnauthorized()
    {
        // Arrange
        _fixture.SetupUserTenant(1, 1, "User");

        // Act & Assert
        await _taskService.Invoking(x => x.DeleteTaskAsync(1))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Only admins can delete tasks.");
    }

    [Fact]
    public async Task DeleteTaskAsync_TaskNotFound_ThrowsException()
    {
        // Arrange
        _fixture.SetupUserTenant(1, 1, "Admin");
        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<TaskEntity>().GetByIdAsync(999))
            .ReturnsAsync((TaskEntity?)null);

        // Act & Assert
        await _taskService.Invoking(x => x.DeleteTaskAsync(999))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Task not found");
    }
}
