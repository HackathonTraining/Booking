using Airbnb.Api.Models.Enums;

namespace Airbnb.Api.DTOs.Users;

public class UserProfileResponse
{
    public required Guid Id { get; init; }
    public required string Email { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Bio { get; init; }
    public string? ProfileImageUrl { get; init; }
    public required UserRole Role { get; init; }
    public required bool IsActive { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
