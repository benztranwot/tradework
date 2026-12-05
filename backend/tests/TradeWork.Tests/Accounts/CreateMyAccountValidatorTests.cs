using FluentValidation.TestHelper;
using TradeWork.Application.Accounts;

namespace TradeWork.Tests.Accounts;

public sealed class CreateMyAccountValidatorTests
{
    private const string ExternalId = "baf9d643-7177-4fb5-b0db-bc3d0da43848";
    private readonly CreateMyAccountValidator _validator = new();

    [Fact]
    public void Valid_command_passes()
    {
        var result = _validator.TestValidate(new CreateMyAccountCommand(ExternalId, "bob@example.com", "client"));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Blank_external_id_fails()
    {
        var result = _validator.TestValidate(new CreateMyAccountCommand("", "bob@example.com", "client"));

        result.ShouldHaveValidationErrorFor(x => x.ExternalId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Invalid_email_fails(string email)
    {
        var result = _validator.TestValidate(new CreateMyAccountCommand(ExternalId, email, "client"));

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("Client")]
    [InlineData("")]
    public void Unknown_role_fails(string role)
    {
        var result = _validator.TestValidate(new CreateMyAccountCommand(ExternalId, "bob@example.com", role));

        result.ShouldHaveValidationErrorFor(x => x.Role);
    }
}