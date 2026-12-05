using FluentValidation;
using TradeWork.Application.Abstractions;
using TradeWork.Application.Common;
using TradeWork.Domain.Users;

namespace TradeWork.Application.Accounts;

public sealed record CreateMyAccountCommand(string ExternalId, string Email, string Role);

public sealed class CreateMyAccountValidator : AbstractValidator<CreateMyAccountCommand>
{
    public CreateMyAccountValidator()
    {
        RuleFor(x => x.ExternalId).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().MaximumLength(254).EmailAddress();
        RuleFor(x => x.Role)
            .Must(role => UserRoleNames.TryParse(role, out _))
            .WithMessage($"Role must be '{UserRoleNames.Client}' or '{UserRoleNames.Pro}'.");
    }
}

public sealed class CreateMyAccountHandler(IUserRepository users, TimeProvider clock)
{
    public async Task<Result<MyAccount>> HandleAsync(
        CreateMyAccountCommand command, CancellationToken cancellationToken)
    {
        var user = User.Register(
            command.ExternalId,
            command.Email,
            UserRoleNames.Parse(command.Role),
            clock.GetUtcNow());

        if (!await users.TryAddAsync(user, cancellationToken))
            return AccountErrors.AlreadyExists;

        return MyAccount.From(user);
    }
}