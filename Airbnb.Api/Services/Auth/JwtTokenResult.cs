namespace Airbnb.Api.Services.Auth;

public class JwtTokenResult
{
    public required string Token { get; init; }
    public required DateTime ExpiresAtUtc { get; init; }
}
