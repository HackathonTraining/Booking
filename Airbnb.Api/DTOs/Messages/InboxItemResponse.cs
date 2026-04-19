namespace Airbnb.Api.DTOs.Messages;

public class InboxItemResponse
{
    public required Guid BookingId { get; init; }
    public required Guid ListingId { get; init; }
    public required string ListingTitle { get; init; }
    public required Guid CounterpartyId { get; init; }
    public required string CounterpartyName { get; init; }
    public string? CounterpartyAvatar { get; init; }
    public required string LastMessage { get; init; }
    public required DateTime LastMessageAtUtc { get; init; }
    public required int UnreadCount { get; init; }
}
