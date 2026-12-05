namespace TradeWork.Domain.Users;

public sealed class User
{
    private User(Guid id, string externalId, string email, UserRole role, DateTimeOffset createdAt)
    {
        Id = id;
        ExternalId = externalId;
        Email = email;
        Role = role;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }
    public string ExternalId { get; }
    public string Email { get; }
    public UserRole Role { get; }
    public DateTimeOffset CreatedAt { get; }

    public static User Register(string externalId, string email, UserRole role, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(externalId);
        if (!Enum.IsDefined(role))
            throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown role.");

        var createdAt = TruncateToMicroseconds(now);
        return new User(Guid.CreateVersion7(createdAt), externalId, NormalizeEmail(email), role, createdAt);
    }

    public static User Restore(
        Guid id, string externalId, string email, UserRole role, DateTimeOffset createdAt) =>
        new(id, externalId, email, role, createdAt);

    public static string NormalizeEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        return email.Trim().ToLowerInvariant();
    }

    private static DateTimeOffset TruncateToMicroseconds(DateTimeOffset value) =>
        value.AddTicks(-(value.Ticks % TimeSpan.TicksPerMicrosecond));
}