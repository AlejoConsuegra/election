using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.User.DTOs;
using Election.CRM.API.Features.User.Validators;
using Election.CRM.API.Features.Role;
using Election.CRM.API.Features.Registro.DTOs;
using Election.CRM.API.Features.Registro.Validators;
using Election.CRM.API.Common.Services;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;
using ApiRegistro = Election.CRM.API.Features.Registro;

namespace Election.CRM.API.Tests.Features.Registro;

public class RegistroServiceTests
{
    [Fact]
    public async Task CreateRegistroAsync_WhenDuplicateCedulaForSameLeader_ShouldThrowInvalidOperationException()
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

        context.Registros.Add(new ApiRegistro.Registro
        {
            IdUser = 10,
            Nombre = "Votante Existente",
            Cedula = "123456789",
            Direccion = "Calle 123",
            Barrio = "Barrio Prueba",
            Celular = "3001234567",
            Puesto = "Puesto 1"
        });
        context.SaveChanges();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Admin", isAdmin: true);

        var validator = new ApiRegistro.Validators.RegistroValidator(context, mockCurrentUser.Object);

        var registroService = new ApiRegistro.RegistroService(
            context,
            validator,
            mockCurrentUser.Object,
            null!
        );

        var createRequest = new CreateRegistroRequest
        {
            IdUser = 10,
            Nombre = "Votante Duplicado",
            Cedula = "123456789",
            Direccion = "Calle 456",
            Barrio = "Barrio Prueba 2",
            Celular = "3009876543",
            Puesto = "Puesto 2"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => registroService.CreateRegistroAsync(createRequest)
        );

        Assert.Contains("ya está registrada", exception.Message);
    }
}