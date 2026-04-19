using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Wishlist;

public class ToggleWishlistRequest
{
    [Required]
    public Guid ListingId { get; set; }
}
