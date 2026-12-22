using Heapify.Domain.Projects.Entities;
using Heapify.Domain.Projects.Enums;
using Heapify.Domain.Users.Entities;
using Heapify.Domain.WorkItems.Entities;
using Heapify.IntegrationTests.Common.Collections;
using Heapify.IntegrationTests.Common.DTO;
using Heapify.IntegrationTests.Common.Extensions;
using Heapify.IntegrationTests.Common.Fixtures;
using Heapify.Presentation.Auth.Endpoints;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace Heapify.IntegrationTests.Common;

[Collection(IntegrationTestCollection.Name)]
public abstract class IntegrationTestBase(IntegrationTestFixture fixture) : IAsyncLifetime
{
    protected DatabaseFixture Database => fixture.Database;
    protected CustomWebApplicationFactory Factory => fixture.Factory;


    public async Task InitializeAsync()
    {
        await fixture.Database.ResetAsync();
        await SeedUser();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    protected HttpClient CreateClient()
    {
        return fixture.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });
    }

    protected async Task SeedUser(
        string username = TestUser.Username,
        string email = TestUser.Email,
        string password = TestUser.Password
    )
    {
        using var client = await CreateClient().WithAntiforgeryAsync();

        var request = new RegisterEndpoint.Request
        {
            Username = username,
            Email = email,
            Password = password
        };

        var response = await client.PostAsJsonAsync("/api/v1/auth/register", request);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Adds a project directly to the database. When <paramref name="memberRole"/> is given,
    /// the user with <paramref name="memberEmail"/> (the default test user) becomes a member with that role.
    /// </summary>
    protected async Task<Project> SeedProjectAsync(
        string name,
        MemberRole? memberRole = null,
        string memberEmail = TestUser.Email,
        Guid? id = null)
    {
        var project = new Project
        {
            Id = id ?? Guid.CreateVersion7(),
            Name = name,
            NextNumber = 1
        };

        await using var dbContext = Database.CreateContext();
        await dbContext.Set<Project>().AddAsync(project);

        if (memberRole is { } role)
        {
            var user = await dbContext.Set<User>().SingleAsync(u => u.Email == memberEmail);

            await dbContext.Set<Member>().AddAsync(new Member
            {
                ProjectId = project.Id,
                UserId = user.Id,
                Role = role
            });
        }

        await dbContext.SaveChangesAsync();
        return project;
    }

    /// <summary>
    /// Adds a work item directly to the database, with the given number. The project's numbering is left unchanged.
    /// </summary>
    protected async Task<WorkItem> SeedWorkItemAsync(
        Guid projectId,
        long number,
        string title,
        string? description = null)
    {
        var workItem = new WorkItem
        {
            Id = Guid.CreateVersion7(),
            ProjectId = projectId,
            Number = number,
            Title = title,
            Description = description
        };

        await using var dbContext = Database.CreateContext();
        await dbContext.Set<WorkItem>().AddAsync(workItem);
        await dbContext.SaveChangesAsync();
        return workItem;
    }
}
