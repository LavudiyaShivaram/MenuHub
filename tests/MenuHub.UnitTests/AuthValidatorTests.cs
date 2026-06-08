using MenuHub.Application.Auth;
using MenuHub.Persistence.Seeding;

namespace MenuHub.UnitTests;

public sealed class AuthValidatorTests
{
    [Fact]
    public void RegisterRequestValidator_AcceptsOwnerRegistration()
    {
        var validator = new RegisterRequestValidator();
        var request = new RegisterRequest(
            "Asha Rao",
            "asha@example.com",
            "MenuHub@123",
            "+919999999999",
            Roles.RestaurantOwner);

        var result = validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void RegisterRequestValidator_RejectsWeakPassword()
    {
        var validator = new RegisterRequestValidator();
        var request = new RegisterRequest(
            "Asha Rao",
            "asha@example.com",
            "password",
            null,
            Roles.Customer);

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(RegisterRequest.Password));
    }

    [Fact]
    public void ResetPasswordRequestValidator_RequiresToken()
    {
        var validator = new ResetPasswordRequestValidator();
        var request = new ResetPasswordRequest(
            "asha@example.com",
            "",
            "MenuHub@123");

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ResetPasswordRequest.Token));
    }
}
