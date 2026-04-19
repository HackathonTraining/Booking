namespace Airbnb.Api.DTOs.Listings;

public class ListingHostResponse
{
    public required Guid Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? ProfileImageUrl { get; init; }
    public string? Bio { get; init; }
}
