using FluentValidation;
using Heapify.Application.Common.Data;
using Heapify.Application.Common.Requests;
using Heapify.Application.Users.Services;
using Heapify.Domain.Projects.Entities;
using Heapify.Domain.Projects.Enums;
using Microsoft.EntityFrameworkCore;

namespace Heapify.Application.Projects.Queries;

public static class GetProject
{
    public sealed record Request
    {
        public required Guid Id { get; init; }
    }

    public sealed record Response
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required MemberRole Role { get; init; }
    }

    public sealed class Handler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IValidator<Request> validator)
        : IRequestHandler<Request, Response>
    {
        public async Task<Response> HandleAsync(Request request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var currentUser = currentUserService.Get();

            // Only reached after the Read authorization succeeded, so the membership exists.
            return await dbContext.Set<Project>()
                .Where(p => p.Id == request.Id)
                .Select(p => new Response
                {
                    Id = p.Id,
                    Name = p.Name,
                    Role = p.Members
                        .Where(m => m.UserId == currentUser.Id)
                        .Select(m => m.Role)
                        .First()
                })
                .FirstAsync(cancellationToken);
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