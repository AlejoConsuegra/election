using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.Votante;
using Election.CRM.API.Features.Votante.Validators;
using Election.CRM.API.Common.Services;
using Election.CRM.API.Common.DTOs;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;
using ApiVotante = Election.CRM.API.Features.Votante;
using ApiRegistro = Election.CRM.API.Features.Registro;

namespace Election.CRM.API.Tests.Features.Votante;

public class VotantePaginatedTests
{
    [Fact]
    public async Task GetPaginatedVotantesAsync_WithBarrioFilter_ShouldReturnOnlyMatchingVotantes()
    {
        // Arrange
        var context = TestDataFactory.CreateInMemoryContext();

        var lider = new ApiUser.User
        {
            Id = 10,
            Nombre = "Líder Prueba",
            Email = "lider@test.com",
            Cedula = "123456789",
            Password = "hashed",
            Municipio = "Ciudad",
            Telefono = "555-0199",
            IdRol = 2
        };
        context.Users.Add(lider);

        var registro = new ApiRegistro.Registro
        {
            IdUser = 10,
            Nombre = "Votante Barrio Centro",
            Cedula = "987654321",
            Direccion = "Calle 1",
            Barrio = "Centro",
            Celular = "3001111111",
            Puesto = "Puesto 1"
        };
        context.Registros.Add(registro);

        var votante = new ApiVotante.Votante
        {
            IdRegistro = registro.Id,
            IpAddress = "192.168.1.1",
            CreatedAt = DateTime.UtcNow
        };
        context.Votantes.Add(votante);

        context.SaveChanges();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Lider", isAdmin: false);
        var validator = new ApiVotante.Validators.VotanteValidator(context);

        var service = new ApiVotante.VotanteService(context, validator, mockCurrentUser.Object);

        var request = new PaginatedRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await service.GetPaginatedVotantesAsync(request, idUser: 10, barrio: "Centro");

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.Items);
        Assert.Equal("Centro", result.Items[0].Barrio);
    }
}