namespace Airbnb.Api.Models.Entities;

public class ListingPhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ListingId { get; set; }
    public string Url { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;

    public Listing Listing { get; set; } = null!;
}
