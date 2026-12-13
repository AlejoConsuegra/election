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
using Election.CRM.API.Common.DTOs;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;

namespace Election.CRM.API.Tests.Features.User;

public class UserServicePaginatedTests
{
    [Fact]
    public async Task GetPaginatedUsersAsync_WhenLider_ShouldOnlyReturnOwnProfile()
    {
        var context = TestDataFactory.CreateInMemoryContext();

        context.Users.Add(new ApiUser.User
        {
            Id = 10,
            Nombre = "Líder Prueba",
            Email = "lider@test.com",
            Cedula = "123456789",
            Password = "hashed_password",
            Municipio = "Ciudad Prueba",
            Telefono = "555-0199",
            IdRol = 2
        });

        context.Users.Add(new ApiUser.User
        {
            Id = 20,
            Nombre = "Otro Líder",
            Email = "otro@test.com",
            Cedula = "987654321",
            Password = "hashed_password",
            Municipio = "Ciudad Prueba",
            Telefono = "555-0200",
            IdRol = 2
        });

        context.Users.Add(new ApiUser.User
        {
            Id = 1,
            Nombre = "SuperAdmin",
            Email = "admin@test.com",
            Cedula = "111111111",
            Password = "hashed_password",
            Municipio = "Ciudad Prueba",
            Telefono = "555-0001",
            IdRol = 1
        });
        context.SaveChanges();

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

        var request = new PaginatedRequest
        {
            PageNumber = 1,
            PageSize = 10
        };

        var result = await userService.GetPaginatedUsersAsync(
            request,
            nombre: null,
            cedula: null,
            email: null,
            municipio: null,
            idRol: null
        );

        Assert.NotNull(result);
        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(10, result.Items[0].Id);
        Assert.Equal("Líder Prueba", result.Items[0].Nombre);
    }
}