using Microsoft.Extensions.Configuration;
using Npgsql;

namespace TradeWork.Infrastructure;

public sealed class DbConnectionFactory(string connectionString)
{
    public const string ConnectionStringName = "Default";

    public string ConnectionString { get; } = connectionString;

    public NpgsqlConnection Create() => new(ConnectionString);

    public static DbConnectionFactory FromConfiguration(IConfiguration configuration) =>
        new(configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Missing ConnectionStrings:{ConnectionStringName}"));
}