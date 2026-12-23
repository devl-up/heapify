using FluentValidation;
using Heapify.Application.Common.Data;
using Heapify.Application.Common.Requests;
using Heapify.Domain.Projects.Entities;
using Microsoft.EntityFrameworkCore;

namespace Heapify.Application.Projects.Commands;

public static class DeleteProject
{
    public sealed record Request
    {
        public required Guid Id { get; init; }
    }

    /// <summary>
    /// Deletes the project permanently. Returns <c>false</c> when no project has that id,
    /// for example because a concurrent request deleted it first.
    /// </summary>
    public sealed class Handler(
        IApplicationDbContext dbContext,
        IValidator<Request> validator) : IRequestHandler<Request, bool>
    {
        public async Task<bool> HandleAsync(Request request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            // One DELETE: the database's ON DELETE CASCADE foreign keys remove the project's
            // memberships and work items in the same statement.
            var deleted = await dbContext.Set<Project>()
                .Where(p => p.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            return deleted > 0;
        }
    }

    internal sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();
        }
    }
}
