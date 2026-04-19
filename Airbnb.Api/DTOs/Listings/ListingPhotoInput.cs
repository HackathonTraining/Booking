using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Listings;

public class ListingPhotoInput
{
    [Required, MaxLength(1000)]
    public string Url { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }

    [Range(0, 1000)]
    public int DisplayOrder { get; set; }
}
