namespace Airbnb.Api.DTOs.Listings;

public class ListingPhotoResponse
{
    public required Guid Id { get; init; }
    public required string Url { get; init; }
    public required bool IsPrimary { get; init; }
    public required int DisplayOrder { get; init; }
}
