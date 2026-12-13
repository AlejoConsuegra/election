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
using Election.CRM.API.Features.Auth;
using Election.CRM.API.Features.Auth.DTOs;
using Election.CRM.API.Features.BlacklistedToken.Services;
using Election.CRM.API.Common.Services;
using Election.CRM.API.Common.Helpers;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;

namespace Election.CRM.API.Tests.Features.Auth;

public class AuthServiceLoginTests
{
    [Fact]
    public async Task LoginAsync_WhenInvalidCredentials_ShouldThrowInvalidOperationException()
    {
        var context = TestDataFactory.CreateInMemoryContext();

        var existingUser = new ApiUser.User
        {
            Id = 20,
            Nombre = "Usuario Existente",
            Email = "existente@test.com",
            Cedula = "987654321",
            Password = BCrypt.Net.BCrypt.HashPassword("Password123!", 11),
            Municipio = "Ciudad Prueba",
            Telefono = "555-0198",
            IdRol = 2
        };
        context.Users.Add(existingUser);
        context.SaveChanges();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 0, roleName: "", isAdmin: false);
        var mockBlacklistService = new Mock<ITokenBlacklistService>();

        var loginAttemptService = new LoginAttemptService();

        var authService = new AuthService(
            context,
            null!,
            null!,
            loginAttemptService,
            null!,
            mockBlacklistService.Object,
            mockCurrentUser.Object
        );

        var loginRequest = new LoginRequest
        {
            Cedula = "987654321",
            Password = "PasswordIncorrecto"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => authService.LoginAsync(loginRequest, "192.168.1.1")
        );

        Assert.Equal("Credenciales inválidas.", exception.Message);
    }
}