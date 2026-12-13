using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.User;
using Election.CRM.API.Features.User.DTOs;
using Election.CRM.API.Features.User.Validators;
using Election.CRM.API.Features.Role;
using Election.CRM.API.Common.Services;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;

namespace Election.CRM.API.Tests.Features.User;

public class UserServiceCreateTests
{
    [Fact]
    public async Task CreateUserAsync_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var context = TestDataFactory.CreateInMemoryContext();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 1, roleName: "Admin", isAdmin: true);
        var validator = new ApiUser.Validators.UserValidator(context, mockCurrentUser.Object);

        var userService = new ApiUser.UserService(
            context,
            validator,
            mockCurrentUser.Object,
            null!, // jwtService
            null!, // loginAttemptService
            null!  // refreshTokenService
        );

        var request = new CreateUserRequest
        {
            Nombre = "Nuevo Líder",
            Email = "nuevo@test.com",
            Cedula = "555666777",
            Password = "PasswordSeguro123!",
            Municipio = "Ciudad Prueba",
            Telefono = "3005556666",
            IdRol = 2
        };

        // Act
        var result = await userService.CreateUserAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Nuevo Líder", result.Nombre);
        Assert.Equal("nuevo@test.com", result.Email);
        Assert.Equal("Lider", result.NombreRol);
    }

    [Fact]
    public async Task CreateUserAsync_WhenTryingToCreateAdmin_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var context = TestDataFactory.CreateInMemoryContext();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 1, roleName: "Admin", isAdmin: true);
        var validator = new ApiUser.Validators.UserValidator(context, mockCurrentUser.Object);

        var userService = new ApiUser.UserService(
            context,
            validator,
            mockCurrentUser.Object,
            null!,
            null!,
            null!
        );

        var request = new CreateUserRequest
        {
            Nombre = "Intento Admin",
            Email = "admin@test.com",
            Cedula = "999888777",
            Password = "PasswordSeguro123!",
            Municipio = "Ciudad",
            Telefono = "3009998888",
            IdRol = 1 // Intenta crear Admin
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => userService.CreateUserAsync(request)
        );

        Assert.Contains("Admin", exception.Message);
    }
}