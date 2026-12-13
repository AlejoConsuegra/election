using Microsoft.EntityFrameworkCore;
using Moq;

using Election.CRM.API.Data;
using Election.CRM.API.Common.Services;
using Election.CRM.API.Features.Role;

namespace Election.CRM.API.Tests.Common;

public static class TestDataFactory
{
    /// <summary>
    /// Crea un contexto InMemory con los 3 roles base (Admin, Lider, Coordinator).
    /// Los usuarios específicos se agregan por test según necesidad.
    /// </summary>
    public static CrmContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<CrmContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new CrmContext(options);

        context.Roles.Add(new Role { Id = 1, NameRol = "Admin" });
        context.Roles.Add(new Role { Id = 2, NameRol = "Lider" });
        context.Roles.Add(new Role { Id = 3, NameRol = "Coordinator" });

        context.SaveChanges();

        return context;
    }

    /// <summary>
    /// Crea un mock de ICurrentUserService con los valores deseados.
    /// </summary>
    public static Mock<ICurrentUserService> CreateMockCurrentUser(int userId, string roleName, bool isAdmin)
    {
        var mock = new Mock<ICurrentUserService>();
        mock.Setup(x => x.UserId).Returns(userId);
        mock.Setup(x => x.RoleName).Returns(roleName);
        mock.Setup(x => x.IsAdmin).Returns(isAdmin);

        if (!isAdmin)
        {
            mock.Setup(x => x.ValidateIsAdmin())
                .Throws(new UnauthorizedAccessException("El usuario no tiene permisos de administrador."));
        }

        return mock;
    }
}