using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Listings;

public class AvailabilityBlockInput
{
    [Required]
    public DateOnly StartDate { get; set; }

    [Required]
    public DateOnly EndDate { get; set; }

    [MaxLength(200)]
    public string? Reason { get; set; }
}
