using TradeWork.Domain.Users;

namespace TradeWork.Application.Accounts;

public sealed record MyAccount(Guid Id, string Email, string Role, DateTimeOffset CreatedAt)
{
    public static MyAccount From(User user) =>
        new(user.Id, user.Email, UserRoleNames.ToName(user.Role), user.CreatedAt);
}