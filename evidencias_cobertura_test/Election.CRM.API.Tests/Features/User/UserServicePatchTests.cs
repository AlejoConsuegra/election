using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.User.DTOs;
using Election.CRM.API.Features.User.Validators;
using Election.CRM.API.Features.Role;
using Election.CRM.API.Common.Services;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;

namespace Election.CRM.API.Tests.Features.User;

public class UserServicePatchTests
{
    private CrmContext CreateInMemoryContext()
    {
        var context = TestDataFactory.CreateInMemoryContext();

        context.Users.Add(new ApiUser.User
        {
            Id = 10,
            Nombre = "Usuario Prueba",
            Email = "prueba@test.com",
            Cedula = "123456789",
            Password = "hashed_password",
            Municipio = "Ciudad Prueba",
            Telefono = "555-0199",
            IdRol = 2
        });
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task PatchUserAsync_WhenNonAdminTriesToChangeRole_ShouldThrowUnauthorizedAccessException()
    {
        var context = CreateInMemoryContext();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Lider", isAdmin: false);
        var mockValidator = new Mock<ApiUser.Validators.UserValidator>(context, mockCurrentUser.Object);

        var userService = new ApiUser.UserService(
            context,
            mockValidator.Object,
            mockCurrentUser.Object,
            null!,
            null!,
            null!
        );

        var request = new PatchUserRequest { IdRol = 1 };

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => userService.PatchUserAsync(10, request)
        );

        Assert.Equal("Solo un Administrador puede modificar el rol de un usuario.", exception.Message);
    }

    [Fact]
    public async Task PatchUserAsync_WhenAdminChangesRole_ShouldSucceed()
    {
        var context = CreateInMemoryContext();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Admin", isAdmin: true);
        var mockValidator = new Mock<ApiUser.Validators.UserValidator>(context, mockCurrentUser.Object);

        var userService = new ApiUser.UserService(
            context,
            mockValidator.Object,
            mockCurrentUser.Object,
            null!,
            null!,
            null!
        );

        var request = new PatchUserRequest { IdRol = 3 };

        await userService.PatchUserAsync(10, request);

        var updatedUser = await context.Users.FindAsync(10);
        Assert.NotNull(updatedUser);
        Assert.Equal(3, updatedUser.IdRol);
    }
}