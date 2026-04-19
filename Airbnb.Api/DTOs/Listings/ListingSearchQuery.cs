using Airbnb.Api.DTOs.Common;
using Airbnb.Api.Models.Enums;

namespace Airbnb.Api.DTOs.Listings;

public class ListingSearchQuery : PaginationQuery
{
    public string? Country { get; set; }
    public string? City { get; set; }
    public DateOnly? CheckInDate { get; set; }
    public DateOnly? CheckOutDate { get; set; }
    public int? GuestsCount { get; set; }
    public decimal? MinPricePerNight { get; set; }
    public decimal? MaxPricePerNight { get; set; }
    public bool? InstantBook { get; set; }
    public List<int> AmenityIds { get; set; } = [];
    public string SortBy { get; set; } = "relevance";
    public bool Descending { get; set; }
    public ListingStatus? Status { get; set; }
}
