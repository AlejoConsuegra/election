using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.Registro.Validators;
using Election.CRM.API.Common.Services;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;

namespace Election.CRM.API.Tests.Features.Registro;

public class RegistroValidatorDuplicateTests
{
    [Fact]
    public async Task ValidateCreateAsync_WhenCedulaAlreadyExistsForLeader_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var context = TestDataFactory.CreateInMemoryContext();

        context.Users.Add(new ApiUser.User
        {
            Id = 10,
            Nombre = "Líder Prueba",
            Email = "lider@test.com",
            Cedula = "123456789",
            Password = "hashed",
            Municipio = "Ciudad",
            Telefono = "555-0199",
            IdRol = 2
        });

        // Registro existente con cédula duplicada
        context.Registros.Add(new Election.CRM.API.Features.Registro.Registro
        {
            IdUser = 10,
            Nombre = "Votante Existente",
            Cedula = "987654321",
            Direccion = "Calle 1",
            Barrio = "Barrio A",
            Celular = "3001111111",
            Puesto = "Puesto 1"
        });

        context.SaveChanges();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Admin", isAdmin: true);
        var validator = new RegistroValidator(context, mockCurrentUser.Object);

        var request = new Election.CRM.API.Features.Registro.DTOs.CreateRegistroRequest
        {
            IdUser = 10,
            Nombre = "Votante Nuevo",
            Cedula = "987654321", // Misma cédula
            Direccion = "Calle 2",
            Barrio = "Barrio B",
            Celular = "3002222222",
            Puesto = "Puesto 2"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => validator.ValidateCreateAsync(request)
        );

        Assert.Contains("ya está registrada", exception.Message);
    }
}