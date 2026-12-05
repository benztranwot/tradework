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

        return new User(Guid.CreateVersion7(now), externalId, NormalizeEmail(email), role, now);
    }

    public static User Restore(
        Guid id, string externalId, string email, UserRole role, DateTimeOffset createdAt) =>
        new(id, externalId, email, role, createdAt);

    public static string NormalizeEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        return email.Trim().ToLowerInvariant();
    }
}