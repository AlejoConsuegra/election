using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Election.CRM.API.Data;
using Election.CRM.API.Common.Services;

using Election.CRM.API.Tests.Common;

namespace Election.CRM.API.Tests.Features.Auth;

public class LoginAttemptServiceTests
{
    [Fact]
    public void IsLockedOut_WhenFiveFailedAttempts_ShouldReturnTrue()
    {
        // Arrange
        var service = new LoginAttemptService();
        var ipAddress = "192.168.1.100";

        // Act: Simular 5 intentos fallidos
        for (int i = 0; i < 5; i++)
        {
            service.RecordFailedAttempt(ipAddress);
        }

        // Assert
        Assert.True(service.IsLockedOut(ipAddress));
        Assert.Equal(0, service.GetRemainingAttempts(ipAddress));
    }

    [Fact]
    public void IsLockedOut_WhenFewerThanFiveAttempts_ShouldReturnFalse()
    {
        // Arrange
        var service = new LoginAttemptService();
        var ipAddress = "192.168.1.100";

        // Act: Solo 3 intentos fallidos
        for (int i = 0; i < 3; i++)
        {
            service.RecordFailedAttempt(ipAddress);
        }

        // Assert
        Assert.False(service.IsLockedOut(ipAddress));
        Assert.Equal(2, service.GetRemainingAttempts(ipAddress));
    }

    [Fact]
    public void ResetAttempts_WhenCalled_ShouldAllowNewAttempts()
    {
        // Arrange
        var service = new LoginAttemptService();
        var ipAddress = "192.168.1.100";

        for (int i = 0; i < 5; i++)
        {
            service.RecordFailedAttempt(ipAddress);
        }

        // Act
        service.ResetAttempts(ipAddress);

        // Assert
        Assert.False(service.IsLockedOut(ipAddress));
        Assert.Equal(5, service.GetRemainingAttempts(ipAddress));
    }
}