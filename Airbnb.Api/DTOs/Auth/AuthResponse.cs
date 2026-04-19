using Airbnb.Api.DTOs.Users;

namespace Airbnb.Api.DTOs.Auth;

public class AuthResponse
{
    public required string Token { get; init; }
    public required DateTime ExpiresAtUtc { get; init; }
    public required UserProfileResponse User { get; init; }
}
