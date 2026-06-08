namespace MenuHub.Application.Auth;

public sealed record AuthResponse(
    Guid UserId,
    string FullName,
    string Email,
    IReadOnlyCollection<string> Roles,
    string Token,
    DateTimeOffset ExpiresAt);

public sealed record RegistrationResponse(
    Guid UserId,
    string FullName,
    string Email,
    string Role,
    bool EmailConfirmed,
    string EmailConfirmationToken);

public sealed record ForgotPasswordResponse(string Email, string? ResetToken);
