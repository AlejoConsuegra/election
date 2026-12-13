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

public class UserValidatorTests
{
    [Fact]
    public async Task ValidateCreateAsync_WhenEmailAlreadyExists_ShouldThrowInvalidOperationException()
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

        context.Users.Add(new ApiUser.User
        {
            Id = 30,
            Nombre = "Usuario Existente",
            Email = "existente@test.com",
            Cedula = "111222333",
            Password = "hashed_password",
            Municipio = "Ciudad Prueba",
            Telefono = "555-0197",
            IdRol = 2
        });
        context.SaveChanges();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Admin", isAdmin: true);

        var validator = new ApiUser.Validators.UserValidator(context, mockCurrentUser.Object);

        var createUserRequest = new CreateUserRequest
        {
            Nombre = "Usuario Nuevo",
            Email = "existente@test.com",
            Cedula = "444555666",
            Password = "Password123!",
            Municipio = "Ciudad Prueba",
            Telefono = "3001234567",
            IdRol = 2
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => validator.ValidateCreateAsync(createUserRequest)
        );

        Assert.Contains("email", exception.Message, StringComparison.OrdinalIgnoreCase);
    }
}