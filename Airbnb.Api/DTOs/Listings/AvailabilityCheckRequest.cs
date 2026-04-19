using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Listings;

public class AvailabilityCheckRequest
{
    [Required]
    public DateOnly CheckInDate { get; set; }

    [Required]
    public DateOnly CheckOutDate { get; set; }

    [Range(1, 50)]
    public int GuestsCount { get; set; }
}
