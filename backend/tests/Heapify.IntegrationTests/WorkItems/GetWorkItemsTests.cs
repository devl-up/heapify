using System.Net;
using System.Text.Json;
using Heapify.Application.Common.DTO;
using Heapify.Application.WorkItems.Queries;
using Heapify.Domain.Projects.Enums;
using Heapify.Domain.WorkItems.Entities;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Microsoft.AspNetCore.Http;

namespace Heapify.IntegrationTests.WorkItems;

public sealed class GetWorkItemsTests(IntegrationTestFixture fixture)
    : IntegrationTestBase(fixture)
{
    private static string Url(Guid projectId) => $"/api/v1/projects/{projectId}/work-items";

    private static string Url(Guid projectId, int index, int size) => $"{Url(projectId)}?index={index}&size={size}";

    private static GetWorkItems.Response ToResponse(WorkItem workItem) => new()
    {
        Id = workItem.Id,
        Number = workItem.Number,
        Title = workItem.Title
    };

    [Fact]
    public async Task Get_WorkItems_ReturnsOk_WhenViewer()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Viewer);
        var workItem = await SeedWorkItemAsync(project.Id, 1, "First item", "Some details");

        // Act
        var response = await client.GetAsync(Url(project.Id, 0, 10));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<PaginatedResponse<GetWorkItems.Response>>();
        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        Assert.Equivalent(new[] { ToResponse(workItem) }, page.Items);

        // The description is not part of the list.
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var item = json.RootElement.GetProperty("items")[0];
        Assert.False(item.TryGetProperty("description", out _));
    }

    [Theory]
    [InlineData(MemberRole.Member)]
    [InlineData(MemberRole.Admin)]
    public async Task Get_WorkItems_ReturnsOk_WhenUserHasAnyRole(MemberRole role)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", role);
        var workItem = await SeedWorkItemAsync(project.Id, 1, "First item");

        // Act
        var page = await client.GetFromJsonAsync<PaginatedResponse<GetWorkItems.Response>>(Url(project.Id, 0, 10));

        // Assert
        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        Assert.Equivalent(new[] { ToResponse(workItem) }, page.Items);
    }

    [Fact]
    public async Task Get_WorkItems_ReturnsOnlyProjectWorkItems_WhenOtherProjectsHaveWorkItems()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var projectA = await SeedProjectAsync("Project A", MemberRole.Member);
        var projectB = await SeedProjectAsync("Project B", MemberRole.Member);
        await SeedWorkItemAsync(projectA.Id, 1, "A1");
        await SeedWorkItemAsync(projectA.Id, 2, "A2");
        var workItemB = await SeedWorkItemAsync(projectB.Id, 1, "B1");

        // Act
        var page = await client.GetFromJsonAsync<PaginatedResponse<GetWorkItems.Response>>(Url(projectB.Id, 0, 10));

        // Assert
        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        Assert.Equivalent(new[] { ToResponse(workItemB) }, page.Items);
    }

    [Fact]
    public async Task Get_WorkItems_ReturnsNewestFirst_WhenPaging()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);
        var item1 = await SeedWorkItemAsync(project.Id, 1, "Item 1");
        var item2 = await SeedWorkItemAsync(project.Id, 2, "Item 2");
        var item3 = await SeedWorkItemAsync(project.Id, 3, "Item 3");

        // Act
        var firstPage = await client.GetFromJsonAsync<PaginatedResponse<GetWorkItems.Response>>(Url(project.Id, 0, 2));
        var secondPage = await client.GetFromJsonAsync<PaginatedResponse<GetWorkItems.Response>>(Url(project.Id, 1, 2));

        // Assert
        Assert.NotNull(firstPage);
        Assert.Equal(3, firstPage.TotalCount);
        Assert.Equal([ToResponse(item3), ToResponse(item2)], firstPage.Items);

        Assert.NotNull(secondPage);
        Assert.Equal(3, secondPage.TotalCount);
        Assert.Equal([ToResponse(item1)], secondPage.Items);
    }

    [Fact]
    public async Task Get_WorkItems_ReturnsEmptyPage_WhenIndexBeyondLastPage()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);
        await SeedWorkItemAsync(project.Id, 1, "Item 1");
        await SeedWorkItemAsync(project.Id, 2, "Item 2");

        // Act
        var page = await client.GetFromJsonAsync<PaginatedResponse<GetWorkItems.Response>>(Url(project.Id, 5, 10));

        // Assert
        Assert.NotNull(page);
        Assert.Equal(2, page.TotalCount);
        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task Get_WorkItems_ReturnsEmptyList_WhenProjectHasNoWorkItems()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var page = await client.GetFromJsonAsync<PaginatedResponse<GetWorkItems.Response>>(Url(project.Id, 0, 10));

        // Assert
        Assert.NotNull(page);
        Assert.Equal(0, page.TotalCount);
        Assert.Empty(page.Items);
    }

    [Theory]
    [InlineData(0, 0, "size")]
    [InlineData(0, 51, "size")]
    [InlineData(-1, 5, "index")]
    [InlineData(42949673, 5, "index")] // above int.MaxValue / 50
    public async Task Get_WorkItems_ReturnsBadRequest_WhenPagingOutOfRange(int index, int size, string expectedField)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.GetAsync(Url(project.Id, index, size));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains(expectedField, problem.Errors.Keys);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?index=0")]
    [InlineData("?size=5")]
    public async Task Get_WorkItems_ReturnsBadRequest_WhenPagingMissing(string query)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1", MemberRole.Member);

        // Act
        var response = await client.GetAsync($"{Url(project.Id)}{query}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_WorkItems_ReturnsForbidden_WhenNotMember()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1");
        await SeedWorkItemAsync(project.Id, 1, "Item 1");

        // Act
        var response = await client.GetAsync(Url(project.Id, 0, 10));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_WorkItems_ReturnsForbidden_WhenProjectDoesNotExist()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var project = await SeedProjectAsync("Project 1");

        // Act
        var notMemberResponse = await client.GetAsync(Url(project.Id, 0, 10));
        var missingResponse = await client.GetAsync(Url(Guid.CreateVersion7(), 0, 10));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, missingResponse.StatusCode);
        Assert.Equal(notMemberResponse.StatusCode, missingResponse.StatusCode);
        Assert.Equivalent(
            await notMemberResponse.ReadComparableProblemAsync(),
            await missingResponse.ReadComparableProblemAsync());
    }

    [Fact]
    public async Task Get_WorkItems_ReturnsNotFound_WhenProjectIdMalformed()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        // Act
        var response = await client.GetAsync("/api/v1/projects/not-an-id/work-items?index=0&size=10");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_WorkItems_ReturnsUnauthorized_WhenNotAuthenticated()
    {
        // Arrange
        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        using var client = CreateClient();

        // Act
        var response = await client.GetAsync(Url(project.Id, 0, 10));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
