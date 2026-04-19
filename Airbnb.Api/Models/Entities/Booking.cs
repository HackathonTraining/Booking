using Airbnb.Api.Models.Enums;

namespace Airbnb.Api.Models.Entities;

public class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ListingId { get; set; }
    public Guid GuestId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public int GuestsCount { get; set; }
    public decimal NightlyRate { get; set; }
    public decimal CleaningFee { get; set; }
    public decimal ServiceFee { get; set; }
    public decimal TotalPrice { get; set; }
    public string? SpecialRequests { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public Listing Listing { get; set; } = null!;
    public User Guest { get; set; } = null!;
    public Payment? Payment { get; set; }
    public Review? Review { get; set; }
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
