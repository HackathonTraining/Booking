using System.ComponentModel.DataAnnotations;

namespace Airbnb.Api.DTOs.Reviews;

public class CreateReviewRequest
{
    [Required]
    public Guid BookingId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(120)]
    public string? Title { get; set; }

    [Required, MaxLength(2000)]
    public string Comment { get; set; } = string.Empty;
}
