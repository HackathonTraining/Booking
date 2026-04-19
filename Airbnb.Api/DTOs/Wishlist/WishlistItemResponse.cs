namespace Airbnb.Api.DTOs.Wishlist;

public class WishlistItemResponse
{
    public required Guid Id { get; init; }
    public required Guid ListingId { get; init; }
    public required string ListingTitle { get; init; }
    public required string ListingCity { get; init; }
    public required decimal PricePerNight { get; init; }
    public string? PrimaryPhotoUrl { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
