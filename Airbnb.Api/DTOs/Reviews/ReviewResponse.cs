namespace Airbnb.Api.DTOs.Reviews;

public class ReviewResponse
{
    public required Guid Id { get; init; }
    public required Guid ListingId { get; init; }
    public required Guid BookingId { get; init; }
    public required Guid AuthorId { get; init; }
    public required string AuthorName { get; init; }
    public string? AuthorAvatar { get; init; }
    public required int Rating { get; init; }
    public string? Title { get; init; }
    public required string Comment { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
