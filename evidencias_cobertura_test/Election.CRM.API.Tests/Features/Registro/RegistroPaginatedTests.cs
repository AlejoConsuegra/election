using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.Registro;
using Election.CRM.API.Features.Registro.Validators;
using Election.CRM.API.Common.Services;
using Election.CRM.API.Common.DTOs;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;
using ApiRegistro = Election.CRM.API.Features.Registro;

namespace Election.CRM.API.Tests.Features.Registro;

public class RegistroPaginatedTests
{
    [Fact]
    public async Task GetPaginatedRegistrosAsync_WithBarrioFilter_ShouldReturnOnlyMatchingRecords()
    {
        // Arrange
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
            Nombre = "Votante Barrio A",
            Cedula = "111111111",
            Direccion = "Calle 1",
            Barrio = "Barrio A",
            Celular = "3001111111",
            Puesto = "Puesto 1"
        });

        context.Registros.Add(new ApiRegistro.Registro
        {
            IdUser = 10,
            Nombre = "Votante Barrio B",
            Cedula = "222222222",
            Direccion = "Calle 2",
            Barrio = "Barrio B",
            Celular = "3002222222",
            Puesto = "Puesto 2"
        });

        context.SaveChanges();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Admin", isAdmin: true);
        var validator = new RegistroValidator(context, mockCurrentUser.Object);

        var registroService = new RegistroService(
            context,
            validator,
            mockCurrentUser.Object,
            null!
        );

        var request = new PaginatedRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await registroService.GetPaginatedRegistrosAsync(request, idUser: null, barrio: "Barrio A", cedula: null);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.Items);
        Assert.Equal("Barrio A", result.Items[0].Barrio);
    }
}