using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Listings;

public class UpdateListingRequest
{
    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(3000)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string PropertyType { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string AddressLine { get; set; } = string.Empty;

    [Range(-90, 90)]
    public decimal Latitude { get; set; }

    [Range(-180, 180)]
    public decimal Longitude { get; set; }

    [Range(1, 50)]
    public int MaxGuests { get; set; }

    [Range(0, 50)]
    public int Bedrooms { get; set; }

    [Range(1, 100)]
    public int Beds { get; set; }

    [Range(0, 50)]
    public decimal Bathrooms { get; set; }

    [Range(1, 100000)]
    public decimal PricePerNight { get; set; }

    [Range(0, 10000)]
    public decimal CleaningFee { get; set; }

    [Range(0, 10000)]
    public decimal ServiceFee { get; set; }

    public bool InstantBook { get; set; }

    public List<int> AmenityIds { get; set; } = [];

    public List<ListingPhotoInput> Photos { get; set; } = [];

    public List<AvailabilityBlockInput> AvailabilityBlocks { get; set; } = [];
}
