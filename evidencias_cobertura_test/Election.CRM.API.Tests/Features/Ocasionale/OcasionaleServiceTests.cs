using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.Ocasionale;
using Election.CRM.API.Features.Ocasionale.Validators;
using Election.CRM.API.Common.Services;
using Election.CRM.API.Common.DTOs;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;
using ApiOcasionale = Election.CRM.API.Features.Ocasionale;
using ApiNombreZona = Election.CRM.API.Features.NombreZona;

namespace Election.CRM.API.Tests.Features.Ocasionale;

public class OcasionaleServiceTests
{
    [Fact]
    public async Task GetPaginatedOcasionalesAsync_WithCedulaFilter_ShouldReturnOnlyMatchingRecords()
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

        var zona = new ApiNombreZona.NombreZona
        {
            NameZona = "Zona Occidental"
        };
        context.NombreZonas.Add(zona);
        context.SaveChanges();

        context.Ocasionales.Add(new ApiOcasionale.Ocasionale
        {
            Nombre = "Ocasional Uno",
            Cedula = "111222333",
            IdUser = 10,
            IdZona = zona.Id,
            IpAddress = "192.168.1.1",
            CreatedAt = DateTime.UtcNow
        });

        context.Ocasionales.Add(new ApiOcasionale.Ocasionale
        {
            Nombre = "Ocasional Dos",
            Cedula = "444555666",
            IdUser = 10,
            IdZona = zona.Id,
            IpAddress = "192.168.1.2",
            CreatedAt = DateTime.UtcNow
        });

        context.SaveChanges();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Lider", isAdmin: false);
        var validator = new ApiOcasionale.Validators.OcasionaleValidator(context, mockCurrentUser.Object);

        var service = new ApiOcasionale.OcasionaleService(context, validator, mockCurrentUser.Object);

        var request = new PaginatedRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await service.GetPaginatedOcasionalesAsync(request, idUser: 10, idZona: null, cedula: "111222333");

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.Items);
        Assert.Equal("111222333", result.Items[0].Cedula);
    }
}