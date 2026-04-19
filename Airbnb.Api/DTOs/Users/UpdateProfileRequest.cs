using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Users;

public class UpdateProfileRequest
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? PhoneNumber { get; set; }

    [MaxLength(300)]
    public string? Bio { get; set; }

    [MaxLength(500)]
    public string? ProfileImageUrl { get; set; }
}
