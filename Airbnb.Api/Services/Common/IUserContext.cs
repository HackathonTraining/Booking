namespace Airbnb.Api.Services.Common;

public interface IUserContext
{
    Guid? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}
