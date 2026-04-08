using FluentAssertions;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.DTOs.User;
using TaskManagement.Application.Validators;

namespace TaskManagement.Tests.Validators;

public class ValidationTests
{
    [Fact]
    public void CreateTaskDtoValidator_ValidTask_PassesValidation()
    {
        // Arrange
        var validator = new CreateTaskDtoValidator();
        var dto = new CreateTaskDto
        {
            Title = "Valid Task",
            Description = "Valid Description"
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateTaskDtoValidator_EmptyTitle_FailsValidation()
    {
        // Arrange
        var validator = new CreateTaskDtoValidator();
        var dto = new CreateTaskDto
        {
            Title = "",
            Description = "Valid Description"
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public void CreateTaskDtoValidator_TitleTooLong_FailsValidation()
    {
        // Arrange
        var validator = new CreateTaskDtoValidator();
        var dto = new CreateTaskDto
        {
            Title = new string('A', 101),
            Description = "Valid Description"
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public void CreateTaskDtoValidator_EmptyDescription_FailsValidation()
    {
        // Arrange
        var validator = new CreateTaskDtoValidator();
        var dto = new CreateTaskDto
        {
            Title = "Valid Task",
            Description = ""
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Description");
    }

    [Fact]
    public void CreateUserDtoValidator_ValidUser_PassesValidation()
    {
        // Arrange
        var validator = new CreateUserDtoValidator();
        var dto = new CreateUserDto
        {
            Name = "John Doe",
            Email = "john@example.com",
            Password = "password123",
            RoleId = 1
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateUserDtoValidator_EmptyName_FailsValidation()
    {
        // Arrange
        var validator = new CreateUserDtoValidator();
        var dto = new CreateUserDto
        {
            Name = "",
            Email = "john@example.com",
            Password = "password123",
            RoleId = 1
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void CreateUserDtoValidator_InvalidEmail_FailsValidation()
    {
        // Arrange
        var validator = new CreateUserDtoValidator();
        var dto = new CreateUserDto
        {
            Name = "John Doe",
            Email = "invalid-email",
            Password = "password123",
            RoleId = 1
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Fact]
    public void CreateUserDtoValidator_ShortPassword_FailsValidation()
    {
        // Arrange
        var validator = new CreateUserDtoValidator();
        var dto = new CreateUserDto
        {
            Name = "John Doe",
            Email = "john@example.com",
            Password = "12345",
            RoleId = 1
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    [Fact]
    public void CreateUserDtoValidator_EmptyRoleId_FailsValidation()
    {
        // Arrange
        var validator = new CreateUserDtoValidator();
        var dto = new CreateUserDto
        {
            Name = "John Doe",
            Email = "john@example.com",
            Password = "password123",
            RoleId = 0
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
