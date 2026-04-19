using Airbnb.Api.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Payments;

public class UpdatePaymentStatusRequest
{
    [Required]
    public PaymentStatus Status { get; set; }
}
