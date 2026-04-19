using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Payments;

public class CreatePaymentRequest
{
    [Required]
    public Guid BookingId { get; set; }
}
