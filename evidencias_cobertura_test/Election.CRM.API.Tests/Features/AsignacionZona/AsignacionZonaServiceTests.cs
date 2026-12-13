using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.AsignacionZona;
using Election.CRM.API.Features.AsignacionZona.Validators;
using Election.CRM.API.Common.DTOs;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;
using ApiAsignacion = Election.CRM.API.Features.AsignacionZona;

namespace Election.CRM.API.Tests.Features.AsignacionZona;

public class AsignacionZonaServiceTests
{
    [Fact]
    public async Task GetPaginatedAsignacionesAsync_WithIdUserFilter_ShouldReturnOnlyUserAssignments()
    {
        // Arrange
        var context = TestDataFactory.CreateInMemoryContext();

        context.Users.Add(new ApiUser.User
        {
            Id = 10,
            Nombre = "Líder Uno",
            Email = "lider1@test.com",
            Cedula = "111111111",
            Password = "hashed",
            Municipio = "Ciudad",
            Telefono = "555-0001",
            IdRol = 2
        });

        context.Users.Add(new ApiUser.User
        {
            Id = 20,
            Nombre = "Líder Dos",
            Email = "lider2@test.com",
            Cedula = "222222222",
            Password = "hashed",
            Municipio = "Ciudad",
            Telefono = "555-0002",
            IdRol = 2
        });

        // Zona de prueba
        var zona = new Election.CRM.API.Features.NombreZona.NombreZona
        {
            NameZona = "Zona Norte"
        };
        context.NombreZonas.Add(zona);
        context.SaveChanges();

        context.AsignacionZonas.Add(new ApiAsignacion.AsignacionZona
        {
            IdUser = 10,
            IdZona = zona.Id,
            CreatedAt = DateTime.UtcNow
        });

        context.AsignacionZonas.Add(new ApiAsignacion.AsignacionZona
        {
            IdUser = 20,
            IdZona = zona.Id,
            CreatedAt = DateTime.UtcNow
        });

        context.SaveChanges();

        var validator = new ApiAsignacion.Validators.AsignacionZonaValidator(context);

        var service = new ApiAsignacion.AsignacionZonaService(context, validator);

        var request = new PaginatedRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await service.GetPaginatedAsignacionesAsync(request, idUser: 10, idZona: null);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.Items);
        Assert.Equal(10, result.Items[0].IdUser);
    }

    [Fact]
    public async Task CreateAsignacionZonaAsync_WithValidData_ShouldCreateAssignment()
    {
        // Arrange
        var context = TestDataFactory.CreateInMemoryContext();

        context.Users.Add(new ApiUser.User
        {
            Id = 10,
            Nombre = "Líder Prueba",
            Email = "lider@test.com",
            Cedula = "111111111",
            Password = "hashed",
            Municipio = "Ciudad",
            Telefono = "555-0001",
            IdRol = 2
        });

        var zona = new Election.CRM.API.Features.NombreZona.NombreZona
        {
            NameZona = "Zona Sur"
        };
        context.NombreZonas.Add(zona);
        context.SaveChanges();

        var validator = new ApiAsignacion.Validators.AsignacionZonaValidator(context);

        var service = new ApiAsignacion.AsignacionZonaService(context, validator);

        var request = new ApiAsignacion.DTOs.CreateAsignacionZonaRequest
        {
            IdUser = 10,
            IdZona = zona.Id
        };

        // Act
        var result = await service.CreateAsignacionZonaAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.IdUser);
        Assert.Equal(zona.Id, result.IdZona);
        Assert.Equal("Zona Sur", result.NameZona);
    }
}