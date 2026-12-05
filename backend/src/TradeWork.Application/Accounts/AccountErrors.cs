using TradeWork.Application.Common;

namespace TradeWork.Application.Accounts;

public static class AccountErrors
{
    public static readonly Error NotFound =
        Error.NotFound("account.not_found", "No account exists for this login yet.");

    public static readonly Error AlreadyExists =
        Error.Conflict("account.already_exists", "An account already exists for this login or email.");
}