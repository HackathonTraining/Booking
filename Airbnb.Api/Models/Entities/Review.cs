namespace Airbnb.Api.Models.Entities;

public class Review
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ListingId { get; set; }
    public Guid BookingId { get; set; }
    public Guid AuthorId { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public Listing Listing { get; set; } = null!;
    public Booking Booking { get; set; } = null!;
    public User Author { get; set; } = null!;
}
