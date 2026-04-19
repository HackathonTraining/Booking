using Airbnb.Api.Data;
using Airbnb.Api.DTOs.Wishlist;
using Airbnb.Api.Mapping;
using Airbnb.Api.Models.Enums;
using Airbnb.Api.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Controllers;

[Route("api/wishlist")]
[Authorize]
public class WishlistController(AppDbContext db, IUserContext userContext) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<WishlistItemResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var items = await db.WishlistItems
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Listing)
                .ThenInclude(x => x.Photos)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Ok(items.Select(x => x.ToWishlistItemResponse()).ToList());
    }

    [HttpPost("toggle")]
    public async Task<IActionResult> Toggle([FromBody] ToggleWishlistRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var listing = await db.Listings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.ListingId, cancellationToken);

        if (listing is null)
        {
            return NotFound(new { error = "Listing not found." });
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (listing.Status != ListingStatus.Published && listing.HostId != userId && !isAdmin)
        {
            return NotFound(new { error = "Listing not found." });
        }

        var existing = await db.WishlistItems
            .FirstOrDefaultAsync(x => x.UserId == userId && x.ListingId == request.ListingId, cancellationToken);

        if (existing is not null)
        {
            db.WishlistItems.Remove(existing);
            await db.SaveChangesAsync(cancellationToken);
            return Ok(new { isInWishlist = false });
        }

        db.WishlistItems.Add(new Airbnb.Api.Models.Entities.WishlistItem
        {
            UserId = userId,
            ListingId = request.ListingId
        });

        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { isInWishlist = true });
    }

    [HttpDelete("{listingId:guid}")]
    public async Task<IActionResult> Remove(Guid listingId, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var existing = await db.WishlistItems
            .FirstOrDefaultAsync(x => x.UserId == userId && x.ListingId == listingId, cancellationToken);

        if (existing is null)
        {
            return NotFound();
        }

        db.WishlistItems.Remove(existing);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
