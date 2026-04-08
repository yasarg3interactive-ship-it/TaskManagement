using FluentAssertions;
using Moq;
using TaskManagement.Application.DTOs.Role;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Tests.Fixtures;

namespace TaskManagement.Tests.Services;

public class RoleServiceTests : IClassFixture<TestFixture>
{
    private readonly TestFixture _fixture;
    private readonly RoleService _roleService;

    public RoleServiceTests(TestFixture fixture)
    {
        _fixture = fixture;
        _roleService = new RoleService(
            _fixture.MockUnitOfWork.Object,
            _fixture.Mapper,
            _fixture.MockTenantProvider.Object
        );
    }

    [Fact]
    public async Task GetAllRolesAsync_ReturnsCompanyRoles()
    {
        // Arrange
        var roles = new List<Role>
        {
            _fixture.CreateTestRole(1, 1, "Admin"),
            _fixture.CreateTestRole(2, 1, "User")
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<Role>().GetAllAsync())
            .ReturnsAsync(roles);

        // Act
        var result = await _roleService.GetAllRolesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateRoleAsync_ValidRole_CreatesSuccessfully()
    {
        // Arrange
        var createDto = new CreateRoleDto
        {
            Name = "CustomRole"
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<Role>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Role, bool>>>()))
            .ReturnsAsync(new List<Role>());

        // Act
        var result = await _roleService.CreateRoleAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("CustomRole");

        _fixture.MockUnitOfWork.Verify(
            x => x.Repository<Role>().AddAsync(It.IsAny<Role>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateRoleAsync_DuplicateRoleName_ThrowsException()
    {
        // Arrange
        var createDto = new CreateRoleDto
        {
            Name = "Admin"
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<Role>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Role, bool>>>()))
            .ReturnsAsync(new List<Role> { _fixture.CreateTestRole(name: "Admin") });

        // Act & Assert
        await _roleService.Invoking(x => x.CreateRoleAsync(createDto))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Role with this name already exists in your company.");
    }

    [Fact]
    public async Task DeleteRoleAsync_ValidRole_SoftDeletes()
    {
        // Arrange
        var role = _fixture.CreateTestRole(1, 1);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<Role>().GetByIdAsync(1))
            .ReturnsAsync(role);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User>());

        // Act
        await _roleService.DeleteRoleAsync(1);

        // Assert - Verify soft delete properties are set
        role.IsDeleted.Should().BeTrue();
        role.DeletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        role.DeletedBy.Should().Be("1");

        // Verify Update was called instead of Remove
        _fixture.MockUnitOfWork.Verify(
            x => x.Repository<Role>().Update(role),
            Times.Once);
    }

    [Fact]
    public async Task DeleteRoleAsync_RoleFromDifferentCompany_ThrowsException()
    {
        // Arrange
        var role = _fixture.CreateTestRole(1, 2); // Different company

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<Role>().GetByIdAsync(1))
            .ReturnsAsync(role);

        // Act & Assert
        await _roleService.Invoking(x => x.DeleteRoleAsync(1))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Role not found.");
    }

    [Fact]
    public async Task DeleteRoleAsync_RoleWithUsers_ThrowsException()
    {
        // Arrange
        var role = _fixture.CreateTestRole(1, 1);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<Role>().GetByIdAsync(1))
            .ReturnsAsync(role);

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User> { _fixture.CreateTestUser(roleId: 1) });

        // Act & Assert
        await _roleService.Invoking(x => x.DeleteRoleAsync(1))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Cannot delete role: Role is assigned to one or more users.");
    }
}
