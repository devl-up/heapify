using System.Net;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;

namespace Heapify.IntegrationTests.Auth;

public sealed class LogoutTests(IntegrationTestFixture fixture) : IntegrationTestBase(fixture)
{
    private const string Url = "/api/v1/auth/logout";

    [Fact]
    public async Task Post_Logout_ReturnsOk_WhenAuthenticated()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        // Act
        var response = await client.PostAsync(Url, null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var meResponse = await client.GetAsync("/api/v1/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, meResponse.StatusCode);
    }

    [Fact]
    public async Task Post_Logout_ReturnsUnauthorized_WhenNotAuthenticated()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        // Act
        var response = await client.PostAsync(Url, null);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_Logout_ReturnsBadRequest_WhenAntiforgeryTokenMissing()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        client.DefaultRequestHeaders.Remove("X-XSRF-TOKEN");

        // Act
        var response = await client.PostAsync(Url, null);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var meResponse = await client.GetAsync("/api/v1/auth/me");
        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);
    }
}
