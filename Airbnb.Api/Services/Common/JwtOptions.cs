namespace Airbnb.Api.Services.Common;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "Airbnb.Api";
    public string Audience { get; set; } = "Airbnb.Client";
    public string SigningKey { get; set; } = "CHANGE_ME_WITH_A_LONG_RANDOM_SECRET_KEY_123456789";
    public int ExpirationMinutes { get; set; } = 120;
}
