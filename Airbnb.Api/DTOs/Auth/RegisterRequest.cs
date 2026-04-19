using Airbnb.Api.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Auth;

public class RegisterRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8), MaxLength(128)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? PhoneNumber { get; set; }

    [MaxLength(300)]
    public string? Bio { get; set; }

    public UserRole Role { get; set; } = UserRole.Guest;
}
