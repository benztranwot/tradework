using Shouldly;
using TradeWork.Domain.Users;

namespace TradeWork.Tests.Users;

public sealed class UserTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Register_normalizes_email()
    {
        var user = User.Register("  Bob@Example.COM ", "hash", UserRole.Client, Now);

        user.Email.ShouldBe("bob@example.com");
    }

    [Fact]
    public void Register_sets_role_time_and_version_7_id()
    {
        var user = User.Register("bob@example.com", "hash", UserRole.Pro, Now);

        user.Role.ShouldBe(UserRole.Pro);
        user.CreatedAt.ShouldBe(Now);
        user.Id.Version.ShouldBe(7);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Register_rejects_blank_email(string email)
    {
        Should.Throw<ArgumentException>(() => User.Register(email, "hash", UserRole.Client, Now));
    }

    [Fact]
    public void Register_rejects_blank_password_hash()
    {
        Should.Throw<ArgumentException>(() => User.Register("bob@example.com", " ", UserRole.Client, Now));
    }
}