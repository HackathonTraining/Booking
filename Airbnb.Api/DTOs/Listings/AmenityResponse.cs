namespace Airbnb.Api.DTOs.Listings;

public class AmenityResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required bool IsCore { get; init; }
}
