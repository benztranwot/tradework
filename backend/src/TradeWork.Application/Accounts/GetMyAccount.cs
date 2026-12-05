using TradeWork.Application.Abstractions;
using TradeWork.Application.Common;

namespace TradeWork.Application.Accounts;

public sealed record GetMyAccountQuery(string ExternalId);

public sealed class GetMyAccountHandler(IUserRepository users)
{
    public async Task<Result<MyAccount>> HandleAsync(
        GetMyAccountQuery query, CancellationToken cancellationToken)
    {
        var user = await users.GetByExternalIdAsync(query.ExternalId, cancellationToken);

        if (user is null)
            return AccountErrors.NotFound;

        return MyAccount.From(user);
    }
}