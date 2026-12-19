using System.Net;
using Heapify.Domain.Users.Entities;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.DTO;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Heapify.Presentation.Auth.Endpoints;
using Microsoft.EntityFrameworkCore;

namespace Heapify.IntegrationTests.Auth;

public sealed class GetMeTests(IntegrationTestFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Get_Me_ReturnsUserInfo_WhenAuthenticated()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        // Act
        var user = await client.GetFromJsonAsync<MeEndpoint.Response>("/api/v1/auth/me");

        // Assert
        var expectedUser = new MeEndpoint.Response { Name = TestUser.Username };
        Assert.NotNull(user);
        Assert.Equivalent(expectedUser, user);
    }

    [Fact]
    public async Task Get_Me_ReturnsUnauthorized_WhenNotAuthenticated()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        // Act
        var response = await client.GetAsync("/api/v1/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Me_ReturnsUnauthorized_WhenUserDeleted()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        await using (var context = Database.CreateContext())
        {
            await context.Set<User>().Where(u => u.Email == TestUser.Email).ExecuteDeleteAsync();
        }

        // Act
        var response = await client.GetAsync("/api/v1/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}