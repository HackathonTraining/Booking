using Airbnb.Api.Models.Enums;

namespace Airbnb.Api.DTOs.Bookings;

public class BookingResponse
{
    public required Guid Id { get; init; }
    public required Guid ListingId { get; init; }
    public required string ListingTitle { get; init; }
    public required string ListingCity { get; init; }
    public required Guid GuestId { get; init; }
    public required string GuestFullName { get; init; }
    public required Guid HostId { get; init; }
    public required string HostFullName { get; init; }
    public required DateOnly CheckInDate { get; init; }
    public required DateOnly CheckOutDate { get; init; }
    public required int GuestsCount { get; init; }
    public required decimal NightlyRate { get; init; }
    public required decimal CleaningFee { get; init; }
    public required decimal ServiceFee { get; init; }
    public required decimal TotalPrice { get; init; }
    public string? SpecialRequests { get; init; }
    public required BookingStatus Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
