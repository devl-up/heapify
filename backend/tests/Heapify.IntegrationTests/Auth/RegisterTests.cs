using System.Net;
using Heapify.Domain.Users.Entities;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.DTO;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Heapify.Presentation.Auth.Endpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Heapify.IntegrationTests.Auth;

public sealed class RegisterTests(IntegrationTestFixture fixture) : IntegrationTestBase(fixture)
{
    private const string Url = "/api/v1/auth/register";

    [Fact]
    public async Task Post_Register_ReturnsOk_WhenValidRequest()
    {
        // Arrange
        using var client = await CreateClient()
            .WithAntiforgeryAsync();

        const string username = "test-2";
        const string email = "test-2@heapify.dev";
        const string password = "Password234";

        var registerRequest = new RegisterEndpoint.Request { Username = username, Email = email, Password = password };

        // Act
        var registerResponse = await client.PostAsJsonAsync(Url, registerRequest);

        // Assert
        registerResponse.EnsureSuccessStatusCode();

        await using var serviceScope = Factory.Services.CreateAsyncScope();
        var userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<User>>();

        var user = await userManager.FindByEmailAsync(email);
        Assert.NotNull(user);

        var passwordValid = await userManager.CheckPasswordAsync(user, password);
        Assert.True(passwordValid);
    }

    [Fact]
    public async Task Post_Register_ReturnsOk_WhenPasswordHasOnlyLowercaseLetters()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        var request = new RegisterEndpoint.Request
        {
            Username = "lowercase",
            Email = "lowercase@heapify.dev",
            Password = "abcdefgh"
        };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("TEST", "other@heapify.dev", TestUser.Password, "username")] // taken, ignoring case
    [InlineData("with space", "other@heapify.dev", TestUser.Password, "username")]
    [InlineData("", "other@heapify.dev", TestUser.Password, "username")]
    [InlineData("other", "not-an-email", TestUser.Password, "email")]
    [InlineData("other", "", TestUser.Password, "email")]
    [InlineData("other", "other@heapify.dev", "short12", "password")]
    [InlineData("other", "other@heapify.dev", "", "password")]
    public async Task Post_Register_ReturnsBadRequest_WhenFieldInvalid(
        string username, string email, string password, string expectedField)
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        var request = new RegisterEndpoint.Request { Username = username, Email = email, Password = password };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains(expectedField, problem.Errors.Keys);

        await AssertOnlyTestUserExists();
    }

    [Fact]
    public async Task Post_Register_ReturnsBadRequest_WhenUsernameTooLong()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        var request = new RegisterEndpoint.Request
        {
            Username = new string('a', 257),
            Email = "long@heapify.dev",
            Password = TestUser.Password
        };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertOnlyTestUserExists();
    }

    [Fact]
    public async Task Post_Register_ReturnsBadRequest_WhenEmailTakenWithoutConfirmingIt()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        var request = new RegisterEndpoint.Request
        {
            Username = "other",
            Email = TestUser.Email.ToUpperInvariant(),
            Password = TestUser.Password
        };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.NotNull(problem);
        var message = Assert.Single(problem.Errors["email"]);
        Assert.Equal("This email address can't be used.", message);

        await AssertOnlyTestUserExists();
    }

    [Fact]
    public async Task Post_Register_ReturnsBadRequest_WhenFieldMissing()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();

        // Act
        var response = await client.PostAsJsonAsync(Url, new { username = "other", email = "other@heapify.dev" });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertOnlyTestUserExists();
    }

    private async Task AssertOnlyTestUserExists()
    {
        await using var context = Database.CreateContext();
        var emails = await context.Set<User>().Select(u => u.Email).ToListAsync();
        Assert.Equal([TestUser.Email], emails);
    }
}
