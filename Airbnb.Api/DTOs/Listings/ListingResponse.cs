using Airbnb.Api.Models.Enums;

namespace Airbnb.Api.DTOs.Listings;

public class ListingResponse
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string PropertyType { get; init; }
    public required string Country { get; init; }
    public required string City { get; init; }
    public required string AddressLine { get; init; }
    public required decimal Latitude { get; init; }
    public required decimal Longitude { get; init; }
    public required int MaxGuests { get; init; }
    public required int Bedrooms { get; init; }
    public required int Beds { get; init; }
    public required decimal Bathrooms { get; init; }
    public required decimal PricePerNight { get; init; }
    public required decimal CleaningFee { get; init; }
    public required decimal ServiceFee { get; init; }
    public required bool InstantBook { get; init; }
    public required ListingStatus Status { get; init; }
    public required double AverageRating { get; init; }
    public required int ReviewCount { get; init; }
    public required ListingHostResponse Host { get; init; }
    public required IReadOnlyCollection<AmenityResponse> Amenities { get; init; }
    public required IReadOnlyCollection<ListingPhotoResponse> Photos { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
