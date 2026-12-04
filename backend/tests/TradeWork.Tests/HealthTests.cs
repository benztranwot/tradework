using System.Net;
using System.Net.Http.Json;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using TradeWork.Infrastructure;

namespace TradeWork.Tests;

[Collection(ApiCollection.Name)]
public sealed class HealthTests(ApiFactory factory)
{
    [Fact]
    public async Task Db_health_reports_connected()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health/db");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<DbHealthResponse>();
        body.ShouldNotBeNull();
        body.Database.ShouldBe("connected");
    }

    [Fact]
    public async Task Migrations_create_users_table()
    {
        var db = factory.Services.GetRequiredService<DbConnectionFactory>();
        await using var conn = db.Create();

        var exists = await conn.ExecuteScalarAsync<bool>(
            "SELECT to_regclass('public.users') IS NOT NULL");

        exists.ShouldBeTrue();
    }

    private sealed record DbHealthResponse(string Database);
}