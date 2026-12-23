using System.Net;
using System.Security.Claims;
using Heapify.Application.Projects.Commands;
using Heapify.Presentation.Common.Endpoints;
using Heapify.Presentation.Common.Enums;
using Heapify.Presentation.Common.Requirements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Heapify.Presentation.Projects.Endpoints;

internal sealed class DeleteProjectEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder builder)
    {
        builder.MapDelete("projects/{id:guid}", HandleAsync)
            .Produces((int)HttpStatusCode.NoContent)
            .Produces((int)HttpStatusCode.Forbidden)
            .WithTags("Projects");
    }

    private static async Task<IResult> HandleAsync(
        ClaimsPrincipal user,
        IAuthorizationService authorizationService,
        DeleteProject.Handler handler,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        // A missing project fails the membership check exactly like one the user isn't in.
        var authorizationResult =
            await authorizationService.AuthorizeAsync(user, id,
                new PermissionRequirement(ProjectPermission.Manage));

        if (!authorizationResult.Succeeded)
        {
            return Results.Forbid();
        }

        var deleted = await handler.HandleAsync(new DeleteProject.Request { Id = id }, cancellationToken);

        // Deleted by a concurrent request after the check: refused like a project that doesn't exist.
        return deleted ? Results.NoContent() : Results.Forbid();
    }
}
