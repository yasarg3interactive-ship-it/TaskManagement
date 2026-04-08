using FluentAssertions;
using Moq;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Tests.Fixtures;

namespace TaskManagement.Tests.Services;

public class AuthServiceTests : IClassFixture<TestFixture>
{
    private readonly TestFixture _fixture;
    private readonly AuthService _authService;

    public AuthServiceTests(TestFixture fixture)
    {
        _fixture = fixture;
        _authService = new AuthService(
            _fixture.MockUnitOfWork.Object,
            _fixture.MockJwtProvider.Object,
            _fixture.MockPasswordHasher.Object
        );
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsLoginResponse()
    {
        // Arrange
        var user = _fixture.CreateTestUser();
        var loginRequest = new LoginRequest
        {
            Email = "test@test.com",
            Password = "password123"
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User> { user });

        _fixture.MockPasswordHasher
            .Setup(x => x.VerifyPassword(loginRequest.Password, user.PasswordHash))
            .Returns(true);

        _fixture.MockJwtProvider
            .Setup(x => x.Generate(user))
            .Returns("test-token");

        // Act
        var result = await _authService.LoginAsync(loginRequest);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be("test-token");
        result.UserId.Should().Be(user.Id);
        result.UserName.Should().Be(user.Name);
        result.CompanyId.Should().Be(user.CompanyId);
        result.Role.Should().Be(user.Role.Name);
    }

    [Fact]
    public async Task LoginAsync_InvalidEmail_ThrowsException()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Email = "wrong@test.com",
            Password = "password123"
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User>());

        // Act & Assert
        await _authService.Invoking(x => x.LoginAsync(loginRequest))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Invalid credentials");
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsException()
    {
        // Arrange
        var user = _fixture.CreateTestUser();
        var loginRequest = new LoginRequest
        {
            Email = "test@test.com",
            Password = "wrongpassword"
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User> { user });

        _fixture.MockPasswordHasher
            .Setup(x => x.VerifyPassword(loginRequest.Password, user.PasswordHash))
            .Returns(false);

        // Act & Assert
        await _authService.Invoking(x => x.LoginAsync(loginRequest))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Invalid credentials");
    }

    [Fact]
    public async Task LoginAsync_UserNotFound_ThrowsException()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Email = "nonexistent@test.com",
            Password = "password123"
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User>());

        // Act & Assert
        await _authService.Invoking(x => x.LoginAsync(loginRequest))
            .Should().ThrowAsync<Exception>()
            .WithMessage("Invalid credentials");
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_VerifyPasswordCalled()
    {
        // Arrange
        var user = _fixture.CreateTestUser();
        var loginRequest = new LoginRequest
        {
            Email = "test@test.com",
            Password = "password123"
        };

        _fixture.MockUnitOfWork
            .Setup(x => x.Repository<User>().FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(new List<User> { user });

        _fixture.MockPasswordHasher
            .Setup(x => x.VerifyPassword(loginRequest.Password, user.PasswordHash))
            .Returns(true);

        _fixture.MockJwtProvider
            .Setup(x => x.Generate(user))
            .Returns("test-token");

        // Act
        await _authService.LoginAsync(loginRequest);

        // Assert
        _fixture.MockPasswordHasher.Verify(
            x => x.VerifyPassword(loginRequest.Password, user.PasswordHash),
            Times.Once);
    }
}
