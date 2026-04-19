namespace Airbnb.Api.Models.Entities;

public class Amenity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool IsCore { get; set; }

    public ICollection<ListingAmenity> ListingAmenities { get; set; } = new List<ListingAmenity>();
}
