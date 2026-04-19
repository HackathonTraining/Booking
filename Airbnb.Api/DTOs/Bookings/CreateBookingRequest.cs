using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Bookings;

public class CreateBookingRequest
{
    [Required]
    public Guid ListingId { get; set; }

    [Required]
    public DateOnly CheckInDate { get; set; }

    [Required]
    public DateOnly CheckOutDate { get; set; }

    [Range(1, 50)]
    public int GuestsCount { get; set; }

    [MaxLength(1000)]
    public string? SpecialRequests { get; set; }
}
