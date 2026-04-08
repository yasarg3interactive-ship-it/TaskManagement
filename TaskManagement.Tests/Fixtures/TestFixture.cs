using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Mappings;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Authentication;

namespace TaskManagement.Tests.Fixtures;

public class TestFixture
{
    public Mock<IUnitOfWork> MockUnitOfWork { get; }
    public Mock<ITenantProvider> MockTenantProvider { get; }
    public Mock<IJwtProvider> MockJwtProvider { get; }
    public Mock<IPasswordHasher> MockPasswordHasher { get; }
    public IMapper Mapper { get; }
    public Mock<IHttpContextAccessor> MockHttpContextAccessor { get; }

    public TestFixture()
    {
        MockUnitOfWork = new Mock<IUnitOfWork>();
        MockTenantProvider = new Mock<ITenantProvider>();
        MockJwtProvider = new Mock<IJwtProvider>();
        MockPasswordHasher = new Mock<IPasswordHasher>();
        MockHttpContextAccessor = new Mock<IHttpContextAccessor>();

        // Configure AutoMapper
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        Mapper = config.CreateMapper();

        // Default tenant provider setup
        MockTenantProvider.Setup(x => x.CompanyId).Returns(1);
        MockTenantProvider.Setup(x => x.UserId).Returns(1);
        MockTenantProvider.Setup(x => x.Role).Returns("Admin");
    }

    public void SetupUserTenant(int userId, int companyId, string role)
    {
        MockTenantProvider.Setup(x => x.UserId).Returns(userId);
        MockTenantProvider.Setup(x => x.CompanyId).Returns(companyId);
        MockTenantProvider.Setup(x => x.Role).Returns(role);
    }

    public User CreateTestUser(int id = 1, int companyId = 1, int roleId = 1, string email = "test@test.com")
    {
        return new User
        {
            Id = id,
            Name = "Test User",
            Email = email,
            PasswordHash = "hashedpassword",
            RoleId = roleId,
            CompanyId = companyId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            Role = new Role { Id = roleId, Name = "Admin", CompanyId = companyId }
        };
    }

    public Role CreateTestRole(int id = 1, int companyId = 1, string name = "Admin")
    {
        return new Role
        {
            Id = id,
            Name = name,
            CompanyId = companyId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public TaskEntity CreateTestTask(int id = 1, int companyId = 1, int createdById = 1, int? assignedToId = null)
    {
        return new TaskEntity
        {
            Id = id,
            Title = "Test Task",
            Description = "Test Description",
            CompanyId = companyId,
            CreatedById = createdById,
            AssignedToId = assignedToId,
            CreatedAt = DateTime.UtcNow
        };
    }
}
