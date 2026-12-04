using Dapper;
using TradeWork.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(sp =>
    new DbConnectionFactory(GetConnectionString(sp.GetRequiredService<IConfiguration>())));

var app = builder.Build();

DatabaseMigrator.Migrate(GetConnectionString(app.Configuration));

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet(
    "/health/db",
    async (DbConnectionFactory db) =>
    {
        await using var conn = db.Create();
        var result = await conn.ExecuteScalarAsync<int>("SELECT 1");
        return Results.Ok(new { database = result == 1 ? "connected" : "error" });
    }
);

app.Run();

static string GetConnectionString(IConfiguration config) =>
    config.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Default");