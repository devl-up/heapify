using FluentValidation;
using Heapify.Application.Common.Data;
using Heapify.Application.Common.Requests;
using Microsoft.EntityFrameworkCore;

namespace Heapify.Application.Projects.Commands;

/// <summary>
/// Takes the project's next item number and moves the numbering on by one, atomically.
/// The caller must run it inside its own transaction: the row lock taken by the update lasts until
/// that transaction ends, so concurrent reservations are serialised, and a rollback releases the number.
/// </summary>
public static class ReserveNextNumber
{
    public sealed record Request
    {
        public required Guid ProjectId { get; init; }
    }

    public sealed class Handler(
        IApplicationDbContext dbContext,
        IValidator<Request> validator) : IRequestHandler<Request, long>
    {
        public async Task<long> HandleAsync(Request request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            // Not composable: Postgres doesn't accept UPDATE ... RETURNING as a subquery,
            // so the result is materialised as is and read in memory.
            var numbers = await dbContext.SqlQuery<long>($"""
                    UPDATE project SET next_number = next_number + 1
                    WHERE id = {request.ProjectId}
                    RETURNING next_number - 1 AS "Value"
                    """)
                .ToListAsync(cancellationToken);

            if (numbers.Count == 0)
            {
                throw new InvalidOperationException($"Project {request.ProjectId} does not exist.");
            }

            return numbers[0];
        }
    }

    internal sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.ProjectId)
                .NotEmpty();
        }
    }
}
