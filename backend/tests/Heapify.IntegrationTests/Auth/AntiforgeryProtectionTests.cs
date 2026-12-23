using System.Net;
using Heapify.Application.Projects.Commands;
using Heapify.Domain.Projects.Entities;
using Heapify.Domain.Projects.Enums;
using Heapify.Domain.Users.Entities;
using Heapify.Domain.WorkItems.Entities;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.DTO;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Heapify.Presentation.Auth.Endpoints;
using Heapify.Presentation.Projects.Endpoints;
using Heapify.Presentation.WorkItems.Endpoints;
using Microsoft.EntityFrameworkCore;

namespace Heapify.IntegrationTests.Auth;

public sealed class AntiforgeryProtectionTests(IntegrationTestFixture fixture) : IntegrationTestBase(fixture)
{
    private const string HeaderName = "X-XSRF-TOKEN";

    [Fact]
    public async Task Post_CreateProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        client.DefaultRequestHeaders.Remove(HeaderName);

        var request = new CreateProject.Request { Name = "Test Project" };

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/projects", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<Project>().AnyAsync());
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsBadRequest_WhenAntiforgeryTokenMissing()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        client.DefaultRequestHeaders.Remove(HeaderName);

        var project = await SeedProjectAsync("Project 1", MemberRole.Member);
        var body = new CreateWorkItemEndpoint.Body { Title = "Item" };

        // Act
        var response = await client.PostAsJsonAsync($"/api/v1/projects/{project.Id}/work-items", body);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<WorkItem>().AnyAsync());
    }

    [Fact]
    public async Task Put_UpdateProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        client.DefaultRequestHeaders.Remove(HeaderName);

        var project = await SeedProjectAsync("Project 1", MemberRole.Member);
        var body = new UpdateProjectEndpoint.Body { Name = "Renamed project" };

        // Act
        var response = await client.PutAsJsonAsync($"/api/v1/projects/{project.Id}", body);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.Equal("Project 1", await context.Set<Project>().Select(p => p.Name).SingleAsync());
    }

    [Fact]
    public async Task Delete_DeleteProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        client.DefaultRequestHeaders.Remove(HeaderName);

        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);

        // Act
        var response = await client.DeleteAsync($"/api/v1/projects/{project.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.True(await context.Set<Project>().AnyAsync(p => p.Id == project.Id));
    }

    [Fact]
    public async Task Post_Register_ReturnsBadRequest_WhenAntiforgeryTokenAltered()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();
        client.DefaultRequestHeaders.Remove(HeaderName);
        client.DefaultRequestHeaders.Add(HeaderName, "altered-token");

        var request = new RegisterEndpoint.Request
        {
            Username = "forged",
            Email = "forged@heapify.dev",
            Password = TestUser.Password
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<User>().AnyAsync(u => u.Email == request.Email));
    }

    [Fact]
    public async Task Get_Projects_ReturnsOk_WhenAntiforgeryTokenMissing()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        client.DefaultRequestHeaders.Remove(HeaderName);

        // Act
        var response = await client.GetAsync("/api/v1/projects?index=0&size=5");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Post_CreateProject_ReturnsBadRequest_WhenTokenIssuedBeforeSignIn()
    {
        // Arrange: token obtained while signed out, then sign in without refreshing it
        using var client = await CreateClient().WithAntiforgeryAsync();

        var login = new LoginEndpoint.Request { Email = TestUser.Email, Password = TestUser.Password };
        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", login);
        loginResponse.EnsureSuccessStatusCode();

        var request = new CreateProject.Request { Name = "Test Project" };

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/projects", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
