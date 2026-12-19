using FluentValidation;
using Heapify.Application.Common.Data;
using Heapify.Application.Common.Requests;
using Heapify.Application.Projects.Commands;
using Heapify.Domain.WorkItems.Entities;

namespace Heapify.Application.WorkItems.Commands;

public static class CreateWorkItem
{
    public sealed record Request
    {
        public required Guid ProjectId { get; init; }
        public required string Title { get; init; }
        public string? Description { get; init; }
    }

    public sealed record Response
    {
        public required Guid Id { get; init; }
        public required long Number { get; init; }
    }

    public sealed class Handler(
        IApplicationDbContext dbContext,
        ReserveNextNumber.Handler reserveNextNumber,
        IValidator<Request> validator) : IRequestHandler<Request, Response>
    {
        public async Task<Response> HandleAsync(Request request, CancellationToken cancellationToken)
        {
            // Validate before reserving, so invalid input never uses up a number.
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            // Disposing without a commit rolls back, which releases the reserved number.
            await using var transaction = await dbContext.BeginTransactionAsync(cancellationToken);

            var number = await reserveNextNumber.HandleAsync(
                new ReserveNextNumber.Request { ProjectId = request.ProjectId },
                cancellationToken);

            var workItem = new WorkItem
            {
                Id = Guid.CreateVersion7(),
                ProjectId = request.ProjectId,
                Number = number,
                Title = request.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim()
            };

            await dbContext.Set<WorkItem>().AddAsync(workItem, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new Response
            {
                Id = workItem.Id,
                Number = workItem.Number
            };
        }
    }

    internal sealed class Validator : AbstractValidator<Request>
    {
        private const int MaximumTitleLength = 200;
        private const int MaximumDescriptionLength = 10_000;

        public Validator()
        {
            RuleFor(x => x.ProjectId)
                .NotEmpty();

            // Title and description are stored trimmed, so the length limits apply to the trimmed values.
            RuleFor(x => x.Title)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(title => title.Trim().Length <= MaximumTitleLength)
                .WithMessage($"'Title' must be {MaximumTitleLength} characters or fewer.");

            RuleFor(x => x.Description)
                .Must(description => description!.Trim().Length <= MaximumDescriptionLength)
                .When(x => x.Description is not null)
                .WithMessage($"'Description' must be {MaximumDescriptionLength} characters or fewer.");
        }
    }
}
