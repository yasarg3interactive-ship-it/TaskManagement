using FluentAssertions;
using Moq;
using TaskManagement.Application.DTOs.User;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Tests.Fixtures;

namespace TaskManagement.Tests.Services;

public class UserServiceTests : IClassFixture<TestFixture>
{
    private readonly TestFixture _fixture;
    private readonly UserService _userService;

    public UserServiceTests(TestFixture fixture)
    {
        _fixture = fixture;
        _userService = new UserService(
            _fixture.MockUnitOfWork.Object,
            _fixture.Mapper,
            _fixture.MockTenantProvider.Object,
            _fixture.MockPasswordHasher.Object
        );
    }

    [Fact]
    public async Task GetAllUsersAsync_ReturnsOnlyCompanyUsers()
    {
        // Arrange
        var users = new List<User>
        {
            _fixture.CreateTestUser(1, 1),
            _fixture.CreateTestUser(2, 1)
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(users);

        // Act
        var result = await _userService.GetAllUsersAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetUserByIdAsync_ExistingUser_ReturnsUser()
    {
        // Arrange
        var user = _fixture.CreateTestUser(1, 1);
        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Email.Should().Be("test@test.com");
    }

    [Fact]
    public async Task GetUserByIdAsync_UserFromDifferentCompany_ReturnsNull()
    {
        // Arrange
        var user = _fixture.CreateTestUser(1, 2); // Different company
        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserByIdAsync(1);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateUserAsync_ValidUser_CreatesSuccessfully()
    {
        // Arrange
        var createDto = new CreateUserDto
        {
            Name = "New User",
            Email = "newuser@test.com",
            Password = "password123",
            RoleId = 2
        };

        var role = _fixture.CreateTestRole(2, 1);
        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<Role>().GetByIdAsync(2))
            .ReturnsAsync(role);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User>());

        _fixture.MockPasswordHasher
            .Setup(x => x.HashPassword("password123"))
            .Returns("hashedpassword");

        // Act
        var result = await _userService.CreateUserAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("New User");
        result.Email.Should().Be("newuser@test.com");

        _fixture.MockUnitOfWork.Verify(
            x => x.Repository<User>().AddAsync(It.IsAny<User>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_DuplicateEmail_ThrowsException()
    {
        // Arrange
        var createDto = new CreateUserDto
        {
            Name = "New User",
            Email = "existing@test.com",
            Password = "password123",
            RoleId = 2
        };

        var role = _fixture.CreateTestRole(2, 1);
        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<Role>().GetByIdAsync(2))
            .ReturnsAsync(role);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User> { _fixture.CreateTestUser(email: "existing@test.com") });

        // Act & Assert
        await _userService.Invoking(x => x.CreateUserAsync(createDto))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Email already exists.");
    }

    [Fact]
    public async Task CreateUserAsync_InvalidRole_ThrowsException()
    {
        // Arrange
        var createDto = new CreateUserDto
        {
            Name = "New User",
            Email = "newuser@test.com",
            Password = "password123",
            RoleId = 999
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<Role>().GetByIdAsync(999))
            .ReturnsAsync((Role?)null);

        // Act & Assert
        await _userService.Invoking(x => x.CreateUserAsync(createDto))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Invalid role: Role does not belong to your company.");
    }

    [Fact]
    public async Task UpdateUserAsync_ValidUpdate_UpdatesSuccessfully()
    {
        // Arrange
        var user = _fixture.CreateTestUser(1, 1);
        var updateDto = new UpdateUserDto
        {
            Name = "Updated Name",
            Email = "updated@test.com",
            IsActive = true
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().GetByIdAsync(1))
            .ReturnsAsync(user);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User>());

        // Act
        var result = await _userService.UpdateUserAsync(1, updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Updated Name");
    }

    [Fact]
    public async Task UpdateUserAsync_UserFromDifferentCompany_ThrowsException()
    {
        // Arrange
        var user = _fixture.CreateTestUser(1, 2); // Different company
        var updateDto = new UpdateUserDto { Name = "Updated" };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act & Assert
        await _userService.Invoking(x => x.UpdateUserAsync(1, updateDto))
            .Should().ThrowAsync<Exception>()
            .WithMessage("User not found.");
    }

    [Fact]
    public async Task DeleteUserAsync_ValidUser_SoftDeletes()
    {
        // Arrange
        _fixture.SetupUserTenant(2, 1, "Admin"); // Different user deleting
        var user = _fixture.CreateTestUser(1, 1);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        await _userService.DeleteUserAsync(1);

        // Assert - Verify soft delete properties are set
        user.IsDeleted.Should().BeTrue();
        user.DeletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        user.DeletedBy.Should().Be("2");

        // Verify Update was called instead of Remove
        _fixture.MockUnitOfWork.Verify(
            x => x.Repository<User>().Update(user),
            Times.Once);
    }

    [Fact]
    public async Task DeleteUserAsync_SelfDeletion_ThrowsException()
    {
        // Arrange
        _fixture.SetupUserTenant(1, 1, "Admin"); // Same user trying to delete
        var user = _fixture.CreateTestUser(1, 1);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act & Assert
        await _userService.Invoking(x => x.DeleteUserAsync(1))
            .Should().ThrowAsync<Exception>()
            .WithMessage("You cannot delete your own account.");
    }
}
