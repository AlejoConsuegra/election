using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Features.Registro;
using Election.CRM.API.Features.Registro.Validators;
using Election.CRM.API.Common.Services;

using Election.CRM.API.Tests.Common;
using ApiUser = Election.CRM.API.Features.User;

namespace Election.CRM.API.Tests.Features.Registro;

public class RegistroCargaMasivaTests
{
    [Fact]
    public async Task CargaMasivaAsync_WhenFileIsNotXlsx_ShouldThrowInvalidOperationException()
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
        context.SaveChanges();

        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Lider", isAdmin: false);
        var validator = new RegistroValidator(context, mockCurrentUser.Object);

        // Mock de IFormFile con extensión .csv
        var mockFile = new Mock<IFormFile>();
        mockFile.Setup(f => f.FileName).Returns("archivo.csv");
        mockFile.Setup(f => f.Length).Returns(1024);
        mockFile.Setup(f => f.OpenReadStream()).Returns(new MemoryStream());

        var registroService = new RegistroService(
            context,
            validator,
            mockCurrentUser.Object,
            null! // excelProcessor - no se usa cuando el archivo es inválido
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => registroService.CargaMasivaAsync(mockFile.Object, null)
        );

        Assert.Contains(".xlsx", exception.Message);
    }

    [Fact]
    public async Task CargaMasivaAsync_WhenFileIsNull_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var context = TestDataFactory.CreateInMemoryContext();
        var mockCurrentUser = TestDataFactory.CreateMockCurrentUser(userId: 10, roleName: "Lider", isAdmin: false);
        var validator = new RegistroValidator(context, mockCurrentUser.Object);

        var registroService = new RegistroService(
            context,
            validator,
            mockCurrentUser.Object,
            null!
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => registroService.CargaMasivaAsync(null!, null)
        );

        Assert.Contains("archivo", exception.Message, StringComparison.OrdinalIgnoreCase);
    }
}