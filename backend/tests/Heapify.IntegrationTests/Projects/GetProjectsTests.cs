using System.Net;
using Heapify.Application.Common.DTO;
using Heapify.Application.Projects.Queries;
using Heapify.Domain.Projects.Enums;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Microsoft.AspNetCore.Http;

namespace Heapify.IntegrationTests.Projects;

public sealed class GetProjectsTests(IntegrationTestFixture fixture)
    : IntegrationTestBase(fixture)
{
    private const string Url = "/api/v1/projects";

    [Fact]
    public async Task Get_Projects_ReturnsOk_WhenAuthenticated()
    {
        // Arrange
        using var client = await CreateClient()
            .AuthenticateAsync();

        var projects = new[]
        {
            await SeedProjectAsync("Project 2", MemberRole.Viewer),
            await SeedProjectAsync("Project 1", MemberRole.Viewer)
        };

        const int index = 0;
        const int size = 1;

        // Act
        var response =
            await client.GetFromJsonAsync<PaginatedResponse<GetProjects.Response>>(
                $"{Url}?index={index}&size={size}");

        // Assert
        Assert.NotNull(response);

        var expectedTotalCount = projects.Length;
        Assert.Equal(expectedTotalCount, response.TotalCount);

        var expectedProjects = projects
            .OrderBy(p => p.Name, StringComparer.InvariantCulture)
            .Select(p => new GetProjects.Response
            {
                Id = p.Id,
                Name = p.Name
            })
            .Skip(index * size)
            .Take(size)
            .ToList();

        Assert.Equivalent(expectedProjects, response.Items);
    }

    [Fact]
    public async Task Get_Projects_ReturnsOnlyMemberProjects_WhenOtherProjectsExist()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        await SeedProjectAsync("A", MemberRole.Member);
        await SeedProjectAsync("B", MemberRole.Member);
        await SeedProjectAsync("C");

        // Act
        var response = await client.GetFromJsonAsync<PaginatedResponse<GetProjects.Response>>(
            $"{Url}?index=0&size=10");

        // Assert
        Assert.NotNull(response);
        Assert.Equal(2, response.TotalCount);
        Assert.Equal(["A", "B"], response.Items.Select(p => p.Name));
    }

    [Fact]
    public async Task Get_Projects_ReturnsProjects_WhenUserHasAnyRole()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        await SeedProjectAsync("Viewer project", MemberRole.Viewer);
        await SeedProjectAsync("Member project", MemberRole.Member);
        await SeedProjectAsync("Admin project", MemberRole.Admin);

        // Act
        var response = await client.GetFromJsonAsync<PaginatedResponse<GetProjects.Response>>(
            $"{Url}?index=0&size=10");

        // Assert
        Assert.NotNull(response);
        Assert.Equal(3, response.TotalCount);
        Assert.Equal(["Admin project", "Member project", "Viewer project"], response.Items.Select(p => p.Name));
    }

    [Fact]
    public async Task Get_Projects_ReturnsCreationOrder_WhenNamesAreEqual()
    {
        // Arrange: same name, ids created at distinct times so creation order is unambiguous
        using var client = await CreateClient().AuthenticateAsync();

        var older = await SeedProjectAsync("Same", MemberRole.Viewer,
            id: Guid.CreateVersion7(DateTimeOffset.UtcNow.AddMinutes(-1)));
        var newer = await SeedProjectAsync("Same", MemberRole.Viewer,
            id: Guid.CreateVersion7(DateTimeOffset.UtcNow));

        // Act
        var firstPage = await client.GetFromJsonAsync<PaginatedResponse<GetProjects.Response>>($"{Url}?index=0&size=1");
        var secondPage = await client.GetFromJsonAsync<PaginatedResponse<GetProjects.Response>>($"{Url}?index=1&size=1");

        // Assert
        Assert.NotNull(firstPage);
        Assert.NotNull(secondPage);
        Assert.Equal(older.Id, Assert.Single(firstPage.Items).Id);
        Assert.Equal(newer.Id, Assert.Single(secondPage.Items).Id);
    }

    [Fact]
    public async Task Get_Projects_ReturnsEmptyPage_WhenIndexBeyondLastPage()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        await SeedProjectAsync("A", MemberRole.Viewer);
        await SeedProjectAsync("B", MemberRole.Viewer);

        // Act
        var response = await client.GetFromJsonAsync<PaginatedResponse<GetProjects.Response>>(
            $"{Url}?index=5&size=10");

        // Assert
        Assert.NotNull(response);
        Assert.Empty(response.Items);
        Assert.Equal(2, response.TotalCount);
    }

    [Theory]
    [InlineData(0, 0, "size")]
    [InlineData(0, 51, "size")]
    [InlineData(-1, 5, "index")]
    [InlineData(42949673, 5, "index")] // above int.MaxValue / 50
    public async Task Get_Projects_ReturnsBadRequest_WhenPagingOutOfRange(int index, int size, string expectedField)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        // Act
        var response = await client.GetAsync($"{Url}?index={index}&size={size}");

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
    public async Task Get_Projects_ReturnsBadRequest_WhenPagingMissing(string query)
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        // Act
        var response = await client.GetAsync($"{Url}{query}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Projects_ReturnsUnauthorized_WhenNotAuthenticated()
    {
        // Arrange
        using var client = CreateClient();

        // Act
        var response = await client.GetAsync($"{Url}?index=0&size=5");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
