using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using TradeWork.Application.Abstractions;
using TradeWork.Domain.Users;

namespace TradeWork.Tests.Infrastructure;

[Collection(ApiCollection.Name)]
public sealed class UserRepositoryTests(ApiFactory factory)
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Added_user_can_be_read_back_by_external_id()
    {
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var user = NewUser(UserRole.Pro);

        (await users.TryAddAsync(user, CancellationToken.None)).ShouldBeTrue();
        var loaded = await users.GetByExternalIdAsync(user.ExternalId, CancellationToken.None);

        loaded.ShouldNotBeNull();
        loaded.Id.ShouldBe(user.Id);
        loaded.Email.ShouldBe(user.Email);
        loaded.Role.ShouldBe(UserRole.Pro);
        loaded.CreatedAt.ShouldBe(Now);
    }

    [Fact]
    public async Task Second_account_for_same_external_id_is_rejected()
    {
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var first = NewUser(UserRole.Client);
        var duplicate = User.Register(first.ExternalId, UniqueEmail(), UserRole.Pro, Now);

        (await users.TryAddAsync(first, CancellationToken.None)).ShouldBeTrue();
        (await users.TryAddAsync(duplicate, CancellationToken.None)).ShouldBeFalse();
    }

    [Fact]
    public async Task Second_account_with_same_email_is_rejected()
    {
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var first = NewUser(UserRole.Client);
        var duplicate = User.Register(Guid.NewGuid().ToString(), first.Email.ToUpperInvariant(), UserRole.Client, Now);

        (await users.TryAddAsync(first, CancellationToken.None)).ShouldBeTrue();
        (await users.TryAddAsync(duplicate, CancellationToken.None)).ShouldBeFalse();
    }

    [Fact]
    public async Task Unknown_external_id_returns_null()
    {
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        var loaded = await users.GetByExternalIdAsync(Guid.NewGuid().ToString(), CancellationToken.None);

        loaded.ShouldBeNull();
    }

    private static User NewUser(UserRole role) =>
        User.Register(Guid.NewGuid().ToString(), UniqueEmail(), role, Now);

    private static string UniqueEmail() => $"{Guid.NewGuid():N}@example.com";
}