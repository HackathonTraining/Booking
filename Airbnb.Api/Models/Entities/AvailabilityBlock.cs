namespace Airbnb.Api.Models.Entities;

public class AvailabilityBlock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ListingId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string? Reason { get; set; }

    public Listing Listing { get; set; } = null!;
}
