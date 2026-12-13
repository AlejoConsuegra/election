using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.User.DTOs;
using Election.CRM.API.Features.User.Validators;
using Election.CRM.API.Features.Role;
using Election.CRM.API.Features.Votante.DTOs;
using Election.CRM.API.Features.Votante.Validators;
using Election.CRM.API.Common.Services;
using Election.CRM.API.Common.DTOs;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;
using ApiVotante = Election.CRM.API.Features.Votante;

namespace Election.CRM.API.Tests.Features.Votante;

public class VotanteServiceTests
{
    [Fact]
    public async Task CreateVotanteAsync_WhenVotanteAlreadyExistsForRegistro_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var context = TestDataFactory.CreateInMemoryContext();

        // Seed: usuario líder con ID 10
        var lider = new ApiUser.User
        {
            Id = 10,
            Nombre = "Líder Prueba",
            Email = "lider@test.com",
            Cedula = "123456789",
            Password = "hashed_password",
            Municipio = "Ciudad Prueba",
            Telefono = "555-0199",
            IdRol = 2
        };
        context.Users.Add(lider);

        // Seed: registro del votante con cédula 987654321 asignado al líder ID 10
        var registro = new Election.CRM.API.Features.Registro.Registro
        {
            IdUser = 10,
            Nombre = "Votante Prueba",
            Cedula = "987654321",
            Direccion = "Calle 123",
            Barrio = "Barrio Prueba",
            Celular = "3001234567",
            Puesto = "Puesto 1"
        };
        context.Registros.Add(registro);

        // Seed: votante existente que ya confirmó este registro (relación 1:1 violada)
        var votanteExistente = new ApiVotante.Votante
        {
            IdRegistro = registro.Id,
            IpAddress = "192.168.1.1",
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };
        context.Votantes.Add(votanteExistente);

        context.SaveChanges();

        // Simulamos el líder autenticado con ID 10
        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Lider", isAdmin: false);

        // Instancia real del validator (no requiere mock, solo necesita context)
        var validator = new VotanteValidator(context);

        var votanteService = new ApiVotante.VotanteService(
            context,
            validator,
            mockCurrentUser.Object
        );

        var createRequest = new CreateVotanteRequest
        {
            Cedula = "987654321" // Misma cédula del registro ya confirmado
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => votanteService.CreateVotanteAsync(createRequest, "192.168.1.1")
        );

        Assert.Contains("votante", exception.Message, StringComparison.OrdinalIgnoreCase);
    }
}