using System.Net;
using Heapify.Domain.Projects.Entities;
using Heapify.Domain.Projects.Enums;
using Heapify.Domain.Users.Entities;
using Heapify.Domain.WorkItems.Entities;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.DTO;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Heapify.Presentation.Projects.Endpoints;
using Heapify.Presentation.WorkItems.Endpoints;
using Microsoft.EntityFrameworkCore;

namespace Heapify.IntegrationTests.Projects;

public sealed class DeleteProjectTests(IntegrationTestFixture fixture) : IntegrationTestBase(fixture)
{
    private const string OtherEmail = "other@heapify.dev";

    [Fact]
    public async Task Delete_DeleteProject_ReturnsNoContent_WhenAdminDeletes()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        await SeedUser("other", OtherEmail);
        await AddMemberAsync(project.Id, OtherEmail, MemberRole.Member);
        await SeedWorkItemAsync(project.Id, 1, "Item 1");
        await SeedWorkItemAsync(project.Id, 2, "Item 2");

        // Act
        var response = await client.DeleteAsync(Url(project.Id));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<Project>().AnyAsync(p => p.Id == project.Id));
        Assert.False(await context.Set<Member>().AnyAsync(m => m.ProjectId == project.Id));
        Assert.False(await context.Set<WorkItem>().AnyAsync(w => w.ProjectId == project.Id));
    }

    [Fact]
    public async Task Delete_DeleteProject_RefusesProjectOperations_WhenProjectDeleted()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        await SeedWorkItemAsync(project.Id, 1, "Item 1");
        var deleteResponse = await client.DeleteAsync(Url(project.Id));
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var missingId = Guid.CreateVersion7();

        // Act and assert: every operation on the deleted project answers as for a project that doesn't exist.
        await AssertSameResponseAsync(
            await client.GetAsync(Url(project.Id)),
            await client.GetAsync(Url(missingId)));

        await AssertSameResponseAsync(
            await client.GetAsync($"{Url(project.Id)}/work-items?index=0&size=10"),
            await client.GetAsync($"{Url(missingId)}/work-items?index=0&size=10"));

        var workItemBody = new CreateWorkItemEndpoint.Body { Title = "Item 2" };
        await AssertSameResponseAsync(
            await client.PostAsJsonAsync($"{Url(project.Id)}/work-items", workItemBody),
            await client.PostAsJsonAsync($"{Url(missingId)}/work-items", workItemBody));

        var updateBody = new UpdateProjectEndpoint.Body { Name = "Renamed project" };
        await AssertSameResponseAsync(
            await client.PutAsJsonAsync(Url(project.Id), updateBody),
            await client.PutAsJsonAsync(Url(missingId), updateBody));
    }

    [Fact]
    public async Task Delete_DeleteProject_RemovesProjectFromList_WhenProjectDeleted()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        var remaining = await SeedProjectAsync("Project 2", MemberRole.Viewer);

        // Act
        var deleteResponse = await client.DeleteAsync(Url(project.Id));
        var listResponse = await client.GetAsync("/api/v1/projects?index=0&size=10");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var list = await listResponse.Content.ReadFromJsonAsync<ProjectList>();
        Assert.NotNull(list);
        Assert.Equal(1, list.TotalCount);
        Assert.Equal([remaining.Id], list.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Delete_DeleteProject_KeepsOtherProjects_WhenProjectDeleted()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        await SeedUser("other", OtherEmail);

        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        await AddMemberAsync(project.Id, OtherEmail, MemberRole.Member);
        await SeedWorkItemAsync(project.Id, 1, "Item 1");

        var other = await SeedProjectAsync("Project 2", MemberRole.Member);
        await AddMemberAsync(other.Id, OtherEmail, MemberRole.Admin);
        await SeedWorkItemAsync(other.Id, 1, "Other item 1");
        await SeedWorkItemAsync(other.Id, 2, "Other item 2");

        // Act
        var response = await client.DeleteAsync(Url(project.Id));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        await using var context = Database.CreateContext();

        var storedOther = await context.Set<Project>().AsNoTracking().SingleAsync();
        Assert.Equivalent(new Project { Id = other.Id, Name = "Project 2", NextNumber = 1 }, storedOther);

        var members = await context.Set<Member>()
            .Where(m => m.ProjectId == other.Id)
            .Join(context.Set<User>(), m => m.UserId, u => u.Id, (m, u) => new { u.Email, m.Role })
            .OrderBy(m => m.Email)
            .ToListAsync();
        Assert.Equal(
            [new { Email = (string?)OtherEmail, Role = MemberRole.Admin }, new { Email = (string?)TestUser.Email, Role = MemberRole.Member }],
            members);

        var workItems = await context.Set<WorkItem>()
            .Where(w => w.ProjectId == other.Id)
            .OrderBy(w => w.Number)
            .Select(w => w.Title)
            .ToListAsync();
        Assert.Equal(["Other item 1", "Other item 2"], workItems);

        Assert.Equal(2, await context.Set<User>().CountAsync());
    }

    [Theory]
    [InlineData(MemberRole.Member)]
    [InlineData(MemberRole.Viewer)]
    public async Task Delete_DeleteProject_ReturnsForbidden_WhenNotAdmin(MemberRole role)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", role);

        // Act
        var response = await client.DeleteAsync(Url(project.Id));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.True(await ProjectExistsAsync(project.Id));
    }

    [Fact]
    public async Task Delete_DeleteProject_ReturnsForbidden_WhenNotMember()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1");

        // Act
        var response = await client.DeleteAsync(Url(project.Id));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.True(await ProjectExistsAsync(project.Id));
    }

    [Fact]
    public async Task Delete_DeleteProject_ReturnsSameForbidden_WhenProjectDoesNotExist()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var otherProject = await SeedProjectAsync("Not mine");

        // Act
        var missingResponse = await client.DeleteAsync(Url(Guid.CreateVersion7()));
        var notMemberResponse = await client.DeleteAsync(Url(otherProject.Id));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, missingResponse.StatusCode);
        await AssertSameResponseAsync(missingResponse, notMemberResponse);
    }

    [Fact]
    public async Task Delete_DeleteProject_ReturnsSameForbidden_WhenProjectAlreadyDeleted()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        var firstResponse = await client.DeleteAsync(Url(project.Id));
        Assert.Equal(HttpStatusCode.NoContent, firstResponse.StatusCode);

        // Act
        var againResponse = await client.DeleteAsync(Url(project.Id));
        var missingResponse = await client.DeleteAsync(Url(Guid.CreateVersion7()));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, againResponse.StatusCode);
        await AssertSameResponseAsync(againResponse, missingResponse);
    }

    [Fact]
    public async Task Delete_DeleteProject_ReturnsNotFound_WhenProjectIdMalformed()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        // Act
        var response = await client.DeleteAsync("/api/v1/projects/not-an-id");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_DeleteProject_ReturnsUnauthorized_WhenNotAuthenticated()
    {
        // Arrange
        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        using var client = await CreateClient().WithAntiforgeryAsync();

        // Act
        var response = await client.DeleteAsync(Url(project.Id));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.True(await ProjectExistsAsync(project.Id));
    }

    private static string Url(Guid projectId)
    {
        return $"/api/v1/projects/{projectId}";
    }

    // Every refusal compared here is the 403 given for a project that doesn't exist or isn't the user's.
    private static async Task AssertSameResponseAsync(HttpResponseMessage expected, HttpResponseMessage actual)
    {
        Assert.Equal(HttpStatusCode.Forbidden, expected.StatusCode);
        Assert.Equal(expected.StatusCode, actual.StatusCode);
        Assert.Equivalent(
            await expected.ReadComparableProblemAsync(),
            await actual.ReadComparableProblemAsync());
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

    private async Task<bool> ProjectExistsAsync(Guid projectId)
    {
        await using var context = Database.CreateContext();
        return await context.Set<Project>().AnyAsync(p => p.Id == projectId);
    }

    private sealed record ProjectList(int TotalCount, List<ProjectListItem> Items);

    private sealed record ProjectListItem(Guid Id);
}
