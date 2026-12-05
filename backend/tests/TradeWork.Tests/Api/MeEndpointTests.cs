using System.Net;
using Shouldly;

namespace TradeWork.Tests.Api;

[Collection(ApiCollection.Name)]
public sealed class MeEndpointTests(ApiFactory factory)
{
    [Fact]
    public async Task Get_me_without_token_returns_401()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/me");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}