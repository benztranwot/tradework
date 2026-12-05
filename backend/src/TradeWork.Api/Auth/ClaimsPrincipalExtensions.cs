using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace TradeWork.Api.Auth;

internal static class ClaimsPrincipalExtensions
{
    public static string GetExternalId(this ClaimsPrincipal user) =>
        user.FindFirstValue(JwtRegisteredClaimNames.Sub)
        ?? throw new InvalidOperationException("Token has no 'sub' claim.");

    public static string GetEmail(this ClaimsPrincipal user) =>
        user.FindFirstValue(JwtRegisteredClaimNames.Email) ?? string.Empty;
}