using Airbnb.Api.Models.Enums;

namespace Airbnb.Api.DTOs.Payments;

public class PaymentResponse
{
    public required Guid Id { get; init; }
    public required Guid BookingId { get; init; }
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }
    public required string Provider { get; init; }
    public string? TransactionReference { get; init; }
    public required PaymentStatus Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public DateTime? PaidAtUtc { get; init; }
}
