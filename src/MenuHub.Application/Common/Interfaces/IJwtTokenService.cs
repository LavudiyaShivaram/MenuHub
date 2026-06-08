using MenuHub.Domain.Identity;

namespace MenuHub.Application.Common.Interfaces;

public interface IJwtTokenService
{
    Task<JwtTokenResult> CreateTokenAsync(ApplicationUser user, CancellationToken cancellationToken = default);
}

public sealed record JwtTokenResult(string Token, DateTimeOffset ExpiresAt, IReadOnlyCollection<string> Roles);
