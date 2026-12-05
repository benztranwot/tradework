using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Shouldly;
using TradeWork.Application.Accounts;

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

    [Fact]
    public async Task Token_for_another_audience_returns_401()
    {
        using var client = factory.CreateAuthenticatedClient(NewSubject(), UniqueEmail(), audience: "some-other-api");

        var response = await client.GetAsync("/api/me");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Get_me_before_creating_account_returns_404()
    {
        using var client = factory.CreateAuthenticatedClient(NewSubject(), UniqueEmail());

        var response = await client.GetAsync("/api/me");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await ReadCodeAsync(response)).ShouldBe("account.not_found");
    }

    [Fact]
    public async Task Create_then_get_returns_the_same_account()
    {
        var email = UniqueEmail();
        using var client = factory.CreateAuthenticatedClient(NewSubject(), email.ToUpperInvariant());

        var created = await client.PostAsJsonAsync("/api/me", new { role = "pro" });
        created.StatusCode.ShouldBe(HttpStatusCode.Created);
        var createdAccount = await created.Content.ReadFromJsonAsync<MyAccount>();
        var fetchedAccount = await client.GetFromJsonAsync<MyAccount>("/api/me");

        createdAccount.ShouldNotBeNull();
        createdAccount.Email.ShouldBe(email);
        createdAccount.Role.ShouldBe("pro");
        fetchedAccount.ShouldBe(createdAccount);
    }

    [Fact]
    public async Task Creating_twice_returns_409()
    {
        using var client = factory.CreateAuthenticatedClient(NewSubject(), UniqueEmail());
        await client.PostAsJsonAsync("/api/me", new { role = "client" });

        var second = await client.PostAsJsonAsync("/api/me", new { role = "pro" });

        second.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await ReadCodeAsync(second)).ShouldBe("account.already_exists");
    }

    [Fact]
    public async Task Unknown_role_returns_400_with_role_error()
    {
        using var client = factory.CreateAuthenticatedClient(NewSubject(), UniqueEmail());

        var response = await client.PostAsJsonAsync("/api/me", new { role = "admin" });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("errors").TryGetProperty("Role", out _).ShouldBeTrue();
    }

    private static string NewSubject() => Guid.NewGuid().ToString();

    private static string UniqueEmail() => $"{Guid.NewGuid():N}@example.com";

    private static async Task<string?> ReadCodeAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("code").GetString();
    }
}