using System.Net;
using System.Security.Claims;
using Heapify.Application.WorkItems.Commands;
using Heapify.Presentation.Common.Endpoints;
using Heapify.Presentation.Common.Enums;
using Heapify.Presentation.Common.Requirements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Heapify.Presentation.WorkItems.Endpoints;

internal sealed class CreateWorkItemEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder builder)
    {
        builder.MapPost("projects/{projectId:guid}/work-items", HandleAsync)
            .Produces<CreateWorkItem.Response>((int)HttpStatusCode.Created)
            .ProducesValidationProblem()
            .Produces((int)HttpStatusCode.Forbidden)
            .WithTags("WorkItems");
    }

    private static async Task<IResult> HandleAsync(
        ClaimsPrincipal user,
        IAuthorizationService authorizationService,
        CreateWorkItem.Handler handler,
        [FromRoute] Guid projectId,
        [FromBody] Body body,
        CancellationToken cancellationToken)
    {
        // A missing project fails the membership check exactly like one the user isn't in.
        var authorizationResult =
            await authorizationService.AuthorizeAsync(user, projectId,
                new PermissionRequirement(ProjectPermission.Write));

        if (!authorizationResult.Succeeded)
        {
            return Results.Forbid();
        }

        var request = new CreateWorkItem.Request
        {
            ProjectId = projectId,
            Title = body.Title,
            Description = body.Description
        };

        var response = await handler.HandleAsync(request, cancellationToken);

        // No Location yet: nothing serves a single work item.
        return Results.Created((string?)null, response);
    }

    public sealed record Body
    {
        public required string Title { get; init; }
        public string? Description { get; init; }
    }
}
