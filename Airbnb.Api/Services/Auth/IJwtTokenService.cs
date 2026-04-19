using Airbnb.Api.Models.Entities;

namespace Airbnb.Api.Services.Auth;

public interface IJwtTokenService
{
    JwtTokenResult GenerateToken(User user);
}
