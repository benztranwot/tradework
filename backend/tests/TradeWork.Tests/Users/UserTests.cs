using Shouldly;
using TradeWork.Domain.Users;

namespace TradeWork.Tests.Users;

public sealed class UserTests
{
    private const string ExternalId = "baf9d643-7177-4fb5-b0db-bc3d0da43848";
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Register_normalizes_email()
    {
        var user = User.Register(ExternalId, "  Bob@Example.COM ", UserRole.Client, Now);

        user.Email.ShouldBe("bob@example.com");
    }

    [Fact]
    public void Register_sets_external_id_role_time_and_version_7_id()
    {
        var user = User.Register(ExternalId, "bob@example.com", UserRole.Pro, Now);

        user.ExternalId.ShouldBe(ExternalId);
        user.Role.ShouldBe(UserRole.Pro);
        user.CreatedAt.ShouldBe(Now);
        user.Id.Version.ShouldBe(7);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Register_rejects_blank_email(string email)
    {
        Should.Throw<ArgumentException>(() => User.Register(ExternalId, email, UserRole.Client, Now));
    }

    [Fact]
    public void Register_rejects_blank_external_id()
    {
        Should.Throw<ArgumentException>(() => User.Register(" ", "bob@example.com", UserRole.Client, Now));
    }

    [Fact]
    public void Register_truncates_created_at_to_microseconds()
    {
        var user = User.Register(ExternalId, "bob@example.com", UserRole.Client, Now.AddTicks(7));

        user.CreatedAt.ShouldBe(Now);
    }
}