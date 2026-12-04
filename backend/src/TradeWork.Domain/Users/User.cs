namespace TradeWork.Domain.Users;

public sealed class User
{
    private User(Guid id, string email, string passwordHash, UserRole role, DateTimeOffset createdAt)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }
    public string Email { get; }
    public string PasswordHash { get; }
    public UserRole Role { get; }
    public DateTimeOffset CreatedAt { get; }

    public static User Register(string email, string passwordHash, UserRole role, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        if (!Enum.IsDefined(role))
            throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown role.");

        return new User(Guid.CreateVersion7(now), NormalizeEmail(email), passwordHash, role, now);
    }

    public static User Restore(
        Guid id, string email, string passwordHash, UserRole role, DateTimeOffset createdAt) =>
        new(id, email, passwordHash, role, createdAt);

    public static string NormalizeEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        return email.Trim().ToLowerInvariant();
    }
}