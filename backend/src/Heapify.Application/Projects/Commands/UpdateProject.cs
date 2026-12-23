using FluentValidation;
using Heapify.Application.Common.Data;
using Heapify.Application.Common.Requests;
using Heapify.Application.Projects.Constants;
using Heapify.Domain.Projects.Entities;
using Microsoft.EntityFrameworkCore;

namespace Heapify.Application.Projects.Commands;

public static class UpdateProject
{
    public sealed record Request
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
    }

    public sealed class Handler(
        IApplicationDbContext dbContext,
        IValidator<Request> validator) : IRequestHandler<Request>
    {
        public async Task HandleAsync(Request request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var name = request.Name.Trim();

            // One UPDATE without a version check: concurrent saves overwrite each other, so the last one wins.
            // The affected rows aren't checked: the Write authorization has just confirmed the project exists.
            // If it is deleted in between, there is nothing left to update, so the save does nothing and the
            // project page then shows that the project can't be found.
            await dbContext.Set<Project>()
                .Where(p => p.Id == request.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Name, name), cancellationToken);
        }
    }

    internal sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            // The name is stored trimmed, so the length limit applies to the trimmed value.
            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(name => name.Trim().Length <= ProjectConstants.MaximumNameLength)
                .WithMessage($"'Name' must be {ProjectConstants.MaximumNameLength} characters or fewer.");
        }
    }
}
