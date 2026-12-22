using System.Net;
using System.Security.Claims;
using Heapify.Application.Projects.Commands;
using Heapify.Presentation.Common.Endpoints;
using Heapify.Presentation.Common.Enums;
using Heapify.Presentation.Common.Requirements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Heapify.Presentation.Projects.Endpoints;

internal sealed class UpdateProjectEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder builder)
    {
        builder.MapPut("projects/{id:guid}", HandleAsync)
            .Produces((int)HttpStatusCode.NoContent)
            .ProducesValidationProblem()
            .Produces((int)HttpStatusCode.Forbidden)
            .WithTags("Projects");
    }

    private static async Task<IResult> HandleAsync(
        ClaimsPrincipal user,
        IAuthorizationService authorizationService,
        UpdateProject.Handler handler,
        [FromRoute] Guid id,
        [FromBody] Body body,
        CancellationToken cancellationToken)
    {
        // A missing project fails the membership check exactly like one the user isn't in.
        var authorizationResult =
            await authorizationService.AuthorizeAsync(user, id,
                new PermissionRequirement(ProjectPermission.Write));

        if (!authorizationResult.Succeeded)
        {
            return Results.Forbid();
        }

        var request = new UpdateProject.Request
        {
            Id = id,
            Name = body.Name
        };

        await handler.HandleAsync(request, cancellationToken);

        return Results.NoContent();
    }

    public sealed record Body
    {
        public required string Name { get; init; }
    }
}
