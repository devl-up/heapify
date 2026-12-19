using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Heapify.Application.Projects.Queries;
using Heapify.Domain.Projects.Enums;
using Heapify.IntegrationTests.Common;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;

namespace Heapify.IntegrationTests.Projects;

public sealed class GetProjectTests(IntegrationTestFixture fixture) : IntegrationTestBase(fixture)
{
    // The API writes enums as strings. Integer values are refused, so a numeric role fails the test.
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    [Theory]
    [InlineData(MemberRole.Viewer)]
    [InlineData(MemberRole.Member)]
    [InlineData(MemberRole.Admin)]
    public async Task Get_Project_ReturnsOk_WhenMemberWithAnyRole(MemberRole role)
    {
        // Arrange
        using var client = await CreateClient()
            .AuthenticateAsync();

        var project = await SeedProjectAsync("Project 1", role);

        // Act
        var response = await client.GetFromJsonAsync<GetProject.Response>($"/api/v1/projects/{project.Id}", JsonOptions);

        // Assert
        Assert.NotNull(response);

        var expectedProject = new GetProject.Response
        {
            Id = project.Id,
            Name = project.Name,
            Role = role
        };

        Assert.Equivalent(expectedProject, response);
    }

    [Fact]
    public async Task Get_Project_ReturnsForbidden_WhenNotViewer()
    {
        // Arrange
        using var client = await CreateClient()
            .AuthenticateAsync();

        var project = await SeedProjectAsync("Project 1");

        // Act
        var response = await client.GetAsync($"/api/v1/projects/{project.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_Project_ReturnsSameForbidden_WhenProjectDoesNotExist()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();
        var otherProject = await SeedProjectAsync("Not mine");

        // Act
        var missingResponse = await client.GetAsync($"/api/v1/projects/{Guid.CreateVersion7()}");
        var notMemberResponse = await client.GetAsync($"/api/v1/projects/{otherProject.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, missingResponse.StatusCode);
        Assert.Equal(notMemberResponse.StatusCode, missingResponse.StatusCode);
        Assert.Equivalent(
            await notMemberResponse.ReadComparableProblemAsync(),
            await missingResponse.ReadComparableProblemAsync());
    }

    [Fact]
    public async Task Get_Project_ReturnsNotFound_WhenIdMalformed()
    {
        // Arrange
        using var client = await CreateClient().AuthenticateAsync();

        // Act
        var response = await client.GetAsync("/api/v1/projects/not-an-id");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_Project_ReturnsUnauthorized_WhenNotAuthenticated()
    {
        // Arrange
        var project = await SeedProjectAsync("Project 1", MemberRole.Admin);
        using var client = CreateClient();

        // Act
        var response = await client.GetAsync($"/api/v1/projects/{project.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
