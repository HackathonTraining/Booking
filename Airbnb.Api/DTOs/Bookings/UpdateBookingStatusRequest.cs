using Airbnb.Api.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Bookings;

public class UpdateBookingStatusRequest
{
    [Required]
    public BookingStatus Status { get; set; }
}
