namespace Airbnb.Api.DTOs.Listings;

public class AvailabilityCheckResponse
{
    public required bool IsAvailable { get; init; }
    public string? Reason { get; init; }
    public decimal? EstimatedTotalPrice { get; init; }
    public int? Nights { get; init; }
}
