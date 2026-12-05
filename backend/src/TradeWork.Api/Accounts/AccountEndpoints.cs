using System.Security.Claims;
using FluentValidation;
using TradeWork.Api.Auth;
using TradeWork.Api.Http;
using TradeWork.Application.Accounts;

namespace TradeWork.Api.Accounts;

public sealed record CreateMyAccountRequest(string Role);

internal static class AccountEndpoints
{
    public static RouteGroupBuilder MapAccountEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/me", GetMyAccount);
        api.MapPost("/me", CreateMyAccount);
        return api;
    }

    private static async Task<IResult> GetMyAccount(
        ClaimsPrincipal user, GetMyAccountHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetMyAccountQuery(user.GetExternalId()), cancellationToken);

        return result.IsSuccess ? TypedResults.Ok(result.Value) : result.Error.ToProblem();
    }

    private static async Task<IResult> CreateMyAccount(
        CreateMyAccountRequest request,
        ClaimsPrincipal user,
        IValidator<CreateMyAccountCommand> validator,
        CreateMyAccountHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateMyAccountCommand(user.GetExternalId(), user.GetEmail(), request.Role);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return TypedResults.ValidationProblem(validation.ToDictionary());

        var result = await handler.HandleAsync(command, cancellationToken);

        return result.IsSuccess ? TypedResults.Created("/api/me", result.Value) : result.Error.ToProblem();
    }
}