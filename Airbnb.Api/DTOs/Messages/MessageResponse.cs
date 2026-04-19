namespace Airbnb.Api.DTOs.Messages;

public class MessageResponse
{
    public required Guid Id { get; init; }
    public required Guid BookingId { get; init; }
    public required Guid SenderId { get; init; }
    public required string SenderName { get; init; }
    public required Guid ReceiverId { get; init; }
    public required string ReceiverName { get; init; }
    public required string Body { get; init; }
    public required bool IsRead { get; init; }
    public required DateTime SentAtUtc { get; init; }
}
