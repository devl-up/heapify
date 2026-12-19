using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.DTO;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Heapify.Presentation.Auth.Endpoints;

namespace Heapify.IntegrationTests.Auth;

public sealed partial class LoginTests(IntegrationTestFixture fixture) : IntegrationTestBase(fixture)
{
    private const string Url = "/api/v1/auth/login";
    private const string AuthCookieName = ".AspNetCore.Identity.Application=";

    [Fact]
    public async Task Post_Login_ReturnsOk_WhenValidRequest()
    {
        // Arrange
        using var client = await CreateClient()
            .WithAntiforgeryAsync();

        var loginRequest = new LoginEndpoint.Request { Email = TestUser.Email, Password = TestUser.Password };

        // Act
        var loginResponse = await client.PostAsJsonAsync(Url, loginRequest);

        // Assert
        Assert.True(loginResponse.Headers.TryGetValues("Set-Cookie", out var cookies));
        var authCookie = cookies.SingleOrDefault(c => c.StartsWith(AuthCookieName));

        Assert.NotNull(authCookie);
        Assert.Contains("httponly", authCookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", authCookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", authCookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_Login_ReturnsOk_WhenEmailCaseDiffers()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        var request = new LoginEndpoint.Request
        {
            Email = TestUser.Email.ToUpperInvariant(),
            Password = TestUser.Password
        };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Post_Login_ReturnsPersistentSevenDayCookie_WhenValidRequest()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();
        var request = new LoginEndpoint.Request { Email = TestUser.Email, Password = TestUser.Password };

        // Act
        var before = DateTimeOffset.UtcNow;
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        response.EnsureSuccessStatusCode();

        var authCookie = response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith(AuthCookieName));
        var expiresMatch = ExpiresRegex().Match(authCookie);
        Assert.True(expiresMatch.Success, "A persistent cookie must carry an expiry date.");

        var expires = DateTimeOffset.Parse(expiresMatch.Groups[1].Value, CultureInfo.InvariantCulture);
        var expected = before.AddDays(7);
        Assert.InRange(expires, expected.AddMinutes(-1), expected.AddMinutes(1));
    }

    [Fact]
    public async Task Post_Login_ReturnsUnauthorized_WhenInvalidRequest()
    {
        // Arrange
        using var client = await CreateClient()
            .WithAntiforgeryAsync();

        var request = new LoginEndpoint.Request { Email = "invalid@heapify.dev", Password = "Password123" };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_Login_ReturnsSameUnauthorized_WhenPasswordWrongOrEmailUnknown()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        var wrongPassword = new LoginEndpoint.Request { Email = TestUser.Email, Password = "WrongPassword1" };
        var unknownEmail = new LoginEndpoint.Request { Email = "unknown@heapify.dev", Password = TestUser.Password };

        // Act
        var wrongPasswordResponse = await client.PostAsJsonAsync(Url, wrongPassword);
        var unknownEmailResponse = await client.PostAsJsonAsync(Url, unknownEmail);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPasswordResponse.StatusCode);
        Assert.Equal(unknownEmailResponse.StatusCode, wrongPasswordResponse.StatusCode);
        Assert.Equivalent(
            await unknownEmailResponse.ReadComparableProblemAsync(),
            await wrongPasswordResponse.ReadComparableProblemAsync());
    }

    [Fact]
    public async Task Post_Login_ReturnsOk_WhenFewerThanFiveFailuresPrecede()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();
        await FailLoginAsync(client, times: 4);

        var request = new LoginEndpoint.Request { Email = TestUser.Email, Password = TestUser.Password };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Post_Login_ReturnsUnauthorized_WhenLockedOutAfterFiveFailures()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();
        await FailLoginAsync(client, times: 5);

        var request = new LoginEndpoint.Request { Email = TestUser.Email, Password = TestUser.Password };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_Login_ReturnsBadRequest_WhenFieldMissing()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        // Act
        var response = await client.PostAsJsonAsync(Url, new { email = TestUser.Email });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_Login_ReturnsBadRequest_WhenAntiforgeryTokenMissing()
    {
        // Arrange
        using var client = CreateClient();
        var request = new LoginEndpoint.Request { Email = TestUser.Email, Password = TestUser.Password };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(response.Headers.TryGetValues("Set-Cookie", out var cookies) &&
                     cookies.Any(c => c.StartsWith(AuthCookieName)));
    }

    private static async Task FailLoginAsync(HttpClient client, int times)
    {
        var request = new LoginEndpoint.Request { Email = TestUser.Email, Password = "WrongPassword1" };

        for (var i = 0; i < times; i++)
        {
            var response = await client.PostAsJsonAsync(Url, request);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    [GeneratedRegex("expires=([^;]+)", RegexOptions.IgnoreCase)]
    private static partial Regex ExpiresRegex();
}
