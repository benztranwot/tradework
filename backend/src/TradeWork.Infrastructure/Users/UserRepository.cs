using Dapper;
using TradeWork.Application.Abstractions;
using TradeWork.Application.Accounts;
using TradeWork.Domain.Users;

namespace TradeWork.Infrastructure.Users;

internal sealed class UserRepository(DbConnectionFactory db) : IUserRepository
{
    private const string SelectByExternalIdSql = """
        SELECT id AS Id, external_id AS ExternalId, email AS Email, role AS Role, created_at AS CreatedAt
        FROM users
        WHERE external_id = @ExternalId
        """;

    private const string InsertSql = """
        INSERT INTO users (id, external_id, email, role, created_at)
        VALUES (@Id, @ExternalId, @Email, @Role, @CreatedAt)
        ON CONFLICT DO NOTHING
        """;

    public async Task<User?> GetByExternalIdAsync(string externalId, CancellationToken cancellationToken)
    {
        await using var connection = db.Create();
        var row = await connection.QuerySingleOrDefaultAsync<UserRow>(new CommandDefinition(
            SelectByExternalIdSql, new { ExternalId = externalId }, cancellationToken: cancellationToken));

        return row?.ToUser();
    }

    public async Task<bool> TryAddAsync(User user, CancellationToken cancellationToken)
    {
        await using var connection = db.Create();
        var inserted = await connection.ExecuteAsync(new CommandDefinition(
            InsertSql,
            new
            {
                user.Id,
                user.ExternalId,
                user.Email,
                Role = UserRoleNames.ToName(user.Role),
                user.CreatedAt,
            },
            cancellationToken: cancellationToken));

        return inserted == 1;
    }

    private sealed record UserRow(Guid Id, string ExternalId, string Email, string Role, DateTime CreatedAt)
    {
        public User ToUser() => User.Restore(
            Id, ExternalId, Email, UserRoleNames.Parse(Role), new DateTimeOffset(CreatedAt, TimeSpan.Zero));
    }
}