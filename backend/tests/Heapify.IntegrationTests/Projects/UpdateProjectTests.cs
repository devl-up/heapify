using System.Net;
using Heapify.Domain.Projects.Entities;
using Heapify.Domain.Projects.Enums;
using Heapify.Domain.Users.Entities;
using Heapify.Domain.WorkItems.Entities;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Heapify.Presentation.Projects.Endpoints;
using Heapify.Presentation.WorkItems.Endpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Heapify.IntegrationTests.Projects;

public sealed class UpdateProjectTests(IntegrationTestFixture fixture) : IntegrationTestBase(fixture)
{
    public static TheoryData<string> InvalidNames => new()
    {
        "",
        "   ",
        new string('a', 51)
    };

    public static TheoryData<string, string> ValidNames => new()
    {
        { "  Padded name  ", "Padded name" },
        { new string('a', 50), new string('a', 50) },
        { $"  {new string('a', 50)}  ", new string('a', 50) }
    };

    [Fact]
    public async Task Put_UpdateProject_ReturnsNoContent_WhenAdminRenames()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        await CreateWorkItemAsync(client, project.Id, "Item 1");
        await CreateWorkItemAsync(client, project.Id, "Item 2");

        // Act
        var response = await client.PutAsJsonAsync(Url(project.Id), Body("Renamed project"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        await using var context = Database.CreateContext();
        var stored = await context.Set<Project>().AsNoTracking().SingleAsync();

        var expectedProject = new Project
        {
            Id = project.Id,
            Name = "Renamed project",
            NextNumber = 3
        };

        Assert.Equivalent(expectedProject, stored);

        var member = await context.Set<Member>().AsNoTracking().SingleAsync();
        Assert.Equal(project.Id, member.ProjectId);
        Assert.Equal(MemberRole.Admin, member.Role);

        var workItems = await context.Set<WorkItem>()
            .Where(w => w.ProjectId == project.Id)
            .OrderBy(w => w.Number)
            .Select(w => new { w.Number, w.Title })
            .ToListAsync();

        Assert.Equal([new { Number = 1L, Title = "Item 1" }, new { Number = 2L, Title = "Item 2" }], workItems);
    }

    [Fact]
    public async Task Put_UpdateProject_ReturnsNoContent_WhenMemberRenames()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.PutAsJsonAsync(Url(project.Id), Body("Renamed project"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("Renamed project", await GetNameAsync(project.Id));
    }

    [Theory]
    [MemberData(nameof(InvalidNames))]
    public async Task Put_UpdateProject_ReturnsBadRequest_WhenNameInvalid(string name)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.PutAsJsonAsync(Url(project.Id), Body(name));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("name", problem.Errors.Keys);

        Assert.Equal("Project 1", await GetNameAsync(project.Id));
    }

    [Theory]
    [MemberData(nameof(ValidNames))]
    public async Task Put_UpdateProject_StoresTrimmedName_WhenNameValid(string name, string expectedName)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.PutAsJsonAsync(Url(project.Id), Body(name));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(expectedName, await GetNameAsync(project.Id));
    }

    [Fact]
    public async Task Put_UpdateProject_ReturnsNoContent_WhenNameUsedByAnotherProject()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var alpha = await SeedProjectAsync("Alpha", MemberRole.Member);
        var beta = await SeedProjectAsync("Beta", MemberRole.Member);

        // Act
        var response = await client.PutAsJsonAsync(Url(beta.Id), Body("Alpha"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("Alpha", await GetNameAsync(alpha.Id));
        Assert.Equal("Alpha", await GetNameAsync(beta.Id));
    }

    [Fact]
    public async Task Put_UpdateProject_ReturnsNoContent_WhenNameUnchanged()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.PutAsJsonAsync(Url(project.Id), Body("Project 1"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        await using var context = Database.CreateContext();
        var stored = await context.Set<Project>().AsNoTracking().SingleAsync();

        var expectedProject = new Project
        {
            Id = project.Id,
            Name = "Project 1",
            NextNumber = 1
        };

        Assert.Equivalent(expectedProject, stored);
    }

    [Fact]
    public async Task Put_UpdateProject_KeepsLastSavedName_WhenTwoUsersSave()
    {
        // Arrange
        const string otherEmail = "other@heapify.dev";
        await SeedUser("other", otherEmail);

        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        await AddMemberAsync(project.Id, otherEmail, MemberRole.Member);

        using var adminClient = await CreateClient().AuthenticateAsync();
        using var memberClient = await CreateClient().AuthenticateAsync(otherEmail);

        // Act
        var adminResponse = await adminClient.PutAsJsonAsync(Url(project.Id), Body("Name A"));
        var memberResponse = await memberClient.PutAsJsonAsync(Url(project.Id), Body("Name B"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, adminResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, memberResponse.StatusCode);
        Assert.Equal("Name B", await GetNameAsync(project.Id));
    }

    [Fact]
    public async Task Put_UpdateProject_ReturnsForbidden_WhenViewer()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Viewer);

        // Act
        var response = await client.PutAsJsonAsync(Url(project.Id), Body("Renamed project"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("Project 1", await GetNameAsync(project.Id));
    }

    [Fact]
    public async Task Put_UpdateProject_ReturnsForbidden_WhenNotMember()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1");

        // Act
        var response = await client.PutAsJsonAsync(Url(project.Id), Body("Renamed project"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("Project 1", await GetNameAsync(project.Id));
    }

    [Fact]
    public async Task Put_UpdateProject_ReturnsSameForbidden_WhenProjectDoesNotExist()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var otherProject = await SeedProjectAsync("Not mine");

        // Act
        var missingResponse = await client.PutAsJsonAsync(Url(Guid.CreateVersion7()), Body("Renamed project"));
        var notMemberResponse = await client.PutAsJsonAsync(Url(otherProject.Id), Body("Renamed project"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, missingResponse.StatusCode);
        Assert.Equal(notMemberResponse.StatusCode, missingResponse.StatusCode);
        Assert.Equivalent(
            await notMemberResponse.ReadComparableProblemAsync(),
            await missingResponse.ReadComparableProblemAsync());
    }

    [Fact]
    public async Task Put_UpdateProject_ReturnsNotFound_WhenProjectIdMalformed()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        // Act
        var response = await client.PutAsJsonAsync("/api/v1/projects/not-an-id", Body("Renamed project"));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_UpdateProject_ReturnsUnauthorized_WhenNotAuthenticated()
    {
        // Arrange
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);
        using var client = await CreateClient().WithAntiforgeryAsync();

        // Act
        var response = await client.PutAsJsonAsync(Url(project.Id), Body("Renamed project"));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Project 1", await GetNameAsync(project.Id));
    }

    private static string Url(Guid projectId)
    {
        return $"/api/v1/projects/{projectId}";
    }

    private static UpdateProjectEndpoint.Body Body(string name)
    {
        return new UpdateProjectEndpoint.Body { Name = name };
    }

    private static async Task CreateWorkItemAsync(HttpClient client, Guid projectId, string title)
    {
        var body = new CreateWorkItemEndpoint.Body { Title = title };
        var response = await client.PostAsJsonAsync($"/api/v1/projects/{projectId}/work-items", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private async Task AddMemberAsync(Guid projectId, string email, MemberRole role)
    {
        await using var context = Database.CreateContext();
        var user = await context.Set<User>().SingleAsync(u => u.Email == email);

        await context.Set<Member>().AddAsync(new Member
        {
            ProjectId = projectId,
            UserId = user.Id,
            Role = role
        });

        await context.SaveChangesAsync();
    }

    private async Task<string> GetNameAsync(Guid projectId)
    {
        await using var context = Database.CreateContext();
        return await context.Set<Project>()
            .Where(p => p.Id == projectId)
            .Select(p => p.Name)
            .SingleAsync();
    }
}
