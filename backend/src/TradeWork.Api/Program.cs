using Dapper;
using TradeWork.Application;
using TradeWork.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

DatabaseMigrator.Migrate(app.Services.GetRequiredService<DbConnectionFactory>().ConnectionString);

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