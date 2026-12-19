using System.Net;
using Heapify.Application.WorkItems.Commands;
using Heapify.Domain.Projects.Entities;
using Heapify.Domain.Projects.Enums;
using Heapify.Domain.WorkItems.Entities;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Heapify.Presentation.WorkItems.Endpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Heapify.IntegrationTests.WorkItems;

public sealed class CreateWorkItemTests(IntegrationTestFixture fixture)
    : IntegrationTestBase(fixture)
{
    public static TheoryData<string> InvalidTitles => new()
    {
        "",
        "   ",
        new string('a', 201)
    };

    public static TheoryData<string, string> ValidTitles => new()
    {
        { "  Padded title  ", "Padded title" },
        { new string('a', 200), new string('a', 200) },
        { $"  {new string('a', 200)}  ", new string('a', 200) }
    };

    public static TheoryData<string?> BlankDescriptions => new()
    {
        null,
        "",
        "  \n \n "
    };

    public static TheoryData<string, string> ValidDescriptions => new()
    {
        { "\n  Line one\n\nLine two  \n\n", "Line one\n\nLine two" },
        { $" \n\n{new string('a', 10_000)}\n \n", new string('a', 10_000) }
    };

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsCreated_WhenValidRequest()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        var body = new CreateWorkItemEndpoint.Body
        {
            Title = "First item",
            Description = "Some details"
        };

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), body);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Null(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<CreateWorkItem.Response>();
        Assert.NotNull(created);
        Assert.Equal(1, created.Number);

        await using var context = Database.CreateContext();
        var workItem = await context.Set<WorkItem>().AsNoTracking().SingleAsync();

        var expectedWorkItem = new WorkItem
        {
            Id = created.Id,
            ProjectId = project.Id,
            Number = 1,
            Title = "First item",
            Description = "Some details"
        };

        Assert.Equivalent(expectedWorkItem, workItem);
    }

    [Theory]
    [InlineData(MemberRole.Member)]
    [InlineData(MemberRole.Admin)]
    public async Task Post_CreateWorkItem_ReturnsCreated_WhenMemberOrAdmin(MemberRole role)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", role);

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body("Item"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.Equal(1, await context.Set<WorkItem>().CountAsync(w => w.ProjectId == project.Id));
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsNextNumber_WhenProjectHasWorkItems()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);
        await CreateWorkItemAsync(client, project.Id, "Item 1");
        await CreateWorkItemAsync(client, project.Id, "Item 2");

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body("Item 3"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<CreateWorkItem.Response>();
        Assert.NotNull(created);
        Assert.Equal(3, created.Number);
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsNumberOne_WhenOtherProjectHasWorkItems()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var projectA = await SeedProjectAsync("Project A", MemberRole.Member);
        var projectB = await SeedProjectAsync("Project B", MemberRole.Member);
        await CreateWorkItemAsync(client, projectA.Id, "Item 1");
        await CreateWorkItemAsync(client, projectA.Id, "Item 2");

        // Act
        var response = await client.PostAsJsonAsync(Url(projectB.Id), Body("Item 1"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<CreateWorkItem.Response>();
        Assert.NotNull(created);
        Assert.Equal(1, created.Number);

        Assert.Equal(3, await GetNextNumberAsync(projectA.Id));
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsDistinctNumbers_WhenCreatedConcurrently()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act: start all requests before awaiting any of them
        var requests = new List<Task<HttpResponseMessage>>();
        for (var i = 1; i <= 10; i++)
        {
            requests.Add(client.PostAsJsonAsync(Url(project.Id), Body($"Item {i}")));
        }

        var responses = await Task.WhenAll(requests);

        // Assert
        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));

        var numbers = new List<long>();
        foreach (var response in responses)
        {
            var created = await response.Content.ReadFromJsonAsync<CreateWorkItem.Response>();
            Assert.NotNull(created);
            numbers.Add(created.Number);
        }

        Assert.Equal(Enumerable.Range(1, 10).Select(n => (long)n), numbers.Order());

        await using var context = Database.CreateContext();
        var storedNumbers = await context.Set<WorkItem>()
            .Where(w => w.ProjectId == project.Id)
            .Select(w => w.Number)
            .OrderBy(n => n)
            .ToListAsync();

        Assert.Equal(Enumerable.Range(1, 10).Select(n => (long)n), storedNumbers);
        Assert.Equal(11, await GetNextNumberAsync(project.Id));
    }

    [Theory]
    [MemberData(nameof(InvalidTitles))]
    public async Task Post_CreateWorkItem_ReturnsBadRequest_WhenTitleInvalid(string title)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body(title));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("title", problem.Errors.Keys);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<WorkItem>().AnyAsync());
        Assert.Equal(1, await GetNextNumberAsync(project.Id));
    }

    [Theory]
    [MemberData(nameof(ValidTitles))]
    public async Task Post_CreateWorkItem_StoresTrimmedTitle_WhenTitleValid(string title, string expectedTitle)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body(title));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await using var context = Database.CreateContext();
        var workItem = await context.Set<WorkItem>().SingleAsync();
        Assert.Equal(expectedTitle, workItem.Title);
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsBadRequest_WhenDescriptionTooLong()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);
        var description = $"  {new string('a', 10_001)}  "; // 10,001 once trimmed

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body("Item", description));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("description", problem.Errors.Keys);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<WorkItem>().AnyAsync());
        Assert.Equal(1, await GetNextNumberAsync(project.Id));
    }

    [Theory]
    [MemberData(nameof(BlankDescriptions))]
    public async Task Post_CreateWorkItem_StoresNoDescription_WhenDescriptionBlank(string? description)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body("Item", description));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await using var context = Database.CreateContext();
        var workItem = await context.Set<WorkItem>().SingleAsync();
        Assert.Null(workItem.Description);
    }

    [Theory]
    [MemberData(nameof(ValidDescriptions))]
    public async Task Post_CreateWorkItem_StoresTrimmedDescription_WhenDescriptionValid(
        string description,
        string expectedDescription)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body("Item", description));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await using var context = Database.CreateContext();
        var workItem = await context.Set<WorkItem>().SingleAsync();
        Assert.Equal(expectedDescription, workItem.Description);
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsForbidden_WhenViewer()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Viewer);

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body("Item"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<WorkItem>().AnyAsync());
        Assert.Equal(1, await GetNextNumberAsync(project.Id));
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsForbidden_WhenNotMember()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1");

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body("Item"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<WorkItem>().AnyAsync());
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsSameForbidden_WhenProjectDoesNotExist()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var otherProject = await SeedProjectAsync("Not mine");

        // Act
        var missingResponse = await client.PostAsJsonAsync(Url(Guid.CreateVersion7()), Body("Item"));
        var notMemberResponse = await client.PostAsJsonAsync(Url(otherProject.Id), Body("Item"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, missingResponse.StatusCode);
        Assert.Equal(notMemberResponse.StatusCode, missingResponse.StatusCode);
        Assert.Equivalent(
            await notMemberResponse.ReadComparableProblemAsync(),
            await missingResponse.ReadComparableProblemAsync());
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsNotFound_WhenProjectIdMalformed()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/projects/not-an-id/work-items", Body("Item"));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsUnauthorized_WhenNotAuthenticated()
    {
        // Arrange
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);
        using var client = await CreateClient().WithAntiforgeryAsync();

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body("Item"));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        await using var context = Database.CreateContext();
        Assert.False(await context.Set<WorkItem>().AnyAsync());
    }

    [Fact]
    public async Task Post_CreateWorkItem_ReturnsCreated_WhenTitleAlreadyUsed()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);
        await CreateWorkItemAsync(client, project.Id, "Fix login");

        // Act
        var response = await client.PostAsJsonAsync(Url(project.Id), Body("Fix login"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await using var context = Database.CreateContext();
        var numbers = await context.Set<WorkItem>()
            .Where(w => w.Title == "Fix login")
            .Select(w => w.Number)
            .OrderBy(n => n)
            .ToListAsync();

        Assert.Equal([1L, 2L], numbers);
    }

    private static string Url(Guid projectId)
    {
        return $"/api/v1/projects/{projectId}/work-items";
    }

    private static CreateWorkItemEndpoint.Body Body(string title, string? description = null)
    {
        return new CreateWorkItemEndpoint.Body
        {
            Title = title,
            Description = description
        };
    }

    private static async Task CreateWorkItemAsync(HttpClient client, Guid projectId, string title)
    {
        var response = await client.PostAsJsonAsync(Url(projectId), Body(title));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private async Task<long> GetNextNumberAsync(Guid projectId)
    {
        await using var context = Database.CreateContext();
        return await context.Set<Project>()
            .Where(p => p.Id == projectId)
            .Select(p => p.NextNumber)
            .SingleAsync();
    }
}
