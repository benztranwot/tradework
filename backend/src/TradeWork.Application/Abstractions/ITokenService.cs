using TradeWork.Domain.Users;

namespace TradeWork.Application.Abstractions;

public interface ITokenService
{
    AccessToken CreateAccessToken(User user);
}