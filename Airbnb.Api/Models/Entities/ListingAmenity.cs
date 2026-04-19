namespace Airbnb.Api.Models.Entities;

public class ListingAmenity
{
    public Guid ListingId { get; set; }
    public int AmenityId { get; set; }

    public Listing Listing { get; set; } = null!;
    public Amenity Amenity { get; set; } = null!;
}
