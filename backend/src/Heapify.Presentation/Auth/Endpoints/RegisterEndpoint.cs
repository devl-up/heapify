using FluentValidation;
using Heapify.Domain.Users.Entities;
using Heapify.Presentation.Common.Endpoints;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Heapify.Presentation.Auth.Endpoints;

internal sealed class RegisterEndpoint : IEndpoint
{
    private const string UsernameField = "username";
    private const string EmailField = "email";
    private const string PasswordField = "password";

    // Don't confirm whether an email address is already registered.
    private const string UnusableEmailMessage = "This email address can't be used.";

    public static void Map(IEndpointRouteBuilder builder)
    {
        builder.MapPost("auth/register", HandleAsync)
            .AllowAnonymous()
            .Produces(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .WithTags("Auth");
    }

    private static async Task<IResult> HandleAsync(
        [FromServices] UserManager<User> userManager,
        [FromServices] IValidator<Request> validator,
        [FromBody] Request request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var user = new User
        {
            Id = Guid.CreateVersion7(),
            UserName = request.Username,
            Email = request.Email
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            return Results.Ok();
        }

        var errors = result.Errors
            .GroupBy(e => GetField(e.Code))
            .ToDictionary(
                g => g.Key,
                g => g.Select(GetMessage).Distinct().ToArray());

        return Results.ValidationProblem(errors);
    }

    private static string GetField(string code)
    {
        if (code.StartsWith("Password", StringComparison.Ordinal))
        {
            return PasswordField;
        }

        if (code.Contains("Email", StringComparison.Ordinal))
        {
            return EmailField;
        }

        return code.Contains("UserName", StringComparison.Ordinal) ? UsernameField : string.Empty;
    }

    private static string GetMessage(IdentityError error)
    {
        return error.Code == nameof(IdentityErrorDescriber.DuplicateEmail)
            ? UnusableEmailMessage
            : error.Description;
    }

    public sealed class Request
    {
        public required string Username { get; init; }
        public required string Email { get; init; }
        public required string Password { get; init; }
    }

    internal sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .MaximumLength(256);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}
