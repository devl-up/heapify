using System.Net;
using Heapify.Application.Projects.Commands;
using Heapify.Domain.Projects.Entities;
using Heapify.Domain.Projects.Enums;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Heapify.IntegrationTests.Projects;

public sealed class CreateProjectTests(IntegrationTestFixture fixture)
    : IntegrationTestBase(fixture)
{
    private const string Url = "/api/v1/projects";

    [Fact]
    public async Task Post_CreateProject_ReturnsCreated_WhenValidRequest()
    {
        // Arrange
        using var client = await CreateClient()
            .AuthenticateAsync();

        var request = new CreateProject.Request
        {
            Name = "Test Project"
        };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var locationId = response.Headers.Location?.OriginalString.Split('/').Last();
        Assert.NotNull(locationId);
        Assert.True(Guid.TryParse(locationId, out var id));

        var expectedProject = new Project
        {
            Id = id,
            Name = request.Name,
            NextNumber = 1
        };

        await using var context = Database.CreateContext();

        var project = await context.Set<Project>()
            .AsNoTracking()
            .FirstAsync(p => p.Id == id);

        Assert.Equivalent(expectedProject, project);

        var members = await context.Set<Member>()
            .Where(m => m.ProjectId == id)
            .Select(m => m.Role)
            .ToListAsync();

        Assert.Single(members);
        Assert.Equal(MemberRole.Admin, members[0]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")] // 51 characters
    public async Task Post_CreateProject_ReturnsBadRequest_WhenNameInvalid(string name)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var request = new CreateProject.Request { Name = name };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("name", problem.Errors.Keys);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<Project>().AnyAsync());
    }

    [Theory]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")] // 50 characters
    [InlineData("  Padded name  ", "Padded name")]
    [InlineData("  aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa  ", "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")] // 50 once trimmed
    public async Task Post_CreateProject_StoresTrimmedName_WhenNameValid(string name, string expectedName)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var request = new CreateProject.Request { Name = name };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await using var context = Database.CreateContext();
        var project = await context.Set<Project>().SingleAsync();
        Assert.Equal(expectedName, project.Name);
    }

    [Fact]
    public async Task Post_CreateProject_ReturnsCreated_WhenNameAlreadyUsed()
    {
        // Arrange
        await SeedProjectAsync("Alpha", MemberRole.Admin);
        using var client = await CreateClient().AuthenticateAsync();
        var request = new CreateProject.Request { Name = "Alpha" };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.Equal(2, await context.Set<Project>().CountAsync(p => p.Name == "Alpha"));
    }

    [Fact]
    public async Task Post_CreateProject_ReturnsUnauthorized_WhenNotAuthenticated()
    {
        // Arrange
        using var client = await CreateClient().WithAntiforgeryAsync();
        var request = new CreateProject.Request { Name = "Test Project" };

        // Act
        var response = await client.PostAsJsonAsync(Url, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<Project>().AnyAsync());
    }
}
