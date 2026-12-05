using TradeWork.Domain.Users;

namespace TradeWork.Application.Accounts;

public static class UserRoleNames
{
    public const string Client = "client";
    public const string Pro = "pro";

    public static string ToName(UserRole role) => role switch
    {
        UserRole.Client => Client,
        UserRole.Pro => Pro,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown role."),
    };

    public static bool TryParse(string? name, out UserRole role)
    {
        switch (name)
        {
            case Client:
                role = UserRole.Client;
                return true;
            case Pro:
                role = UserRole.Pro;
                return true;
            default:
                role = default;
                return false;
        }
    }

    public static UserRole Parse(string name) =>
        TryParse(name, out var role)
            ? role
            : throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown role.");
}