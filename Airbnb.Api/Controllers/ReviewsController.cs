using Airbnb.Api.Data;
using Airbnb.Api.DTOs.Common;
using Airbnb.Api.DTOs.Reviews;
using Airbnb.Api.Mapping;
using Airbnb.Api.Models.Entities;
using Airbnb.Api.Models.Enums;
using Airbnb.Api.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Controllers;

[Route("api/reviews")]
public class ReviewsController(AppDbContext db, IUserContext userContext) : BaseApiController
{
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ReviewResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var booking = await db.Bookings
            .AsNoTracking()
            .Include(x => x.Listing)
            .FirstOrDefaultAsync(x => x.Id == request.BookingId, cancellationToken);

        if (booking is null)
        {
            return NotFound(new { error = "Booking not found." });
        }

        if (booking.GuestId != userId)
        {
            return Forbid();
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var isFinishedStay = booking.Status == BookingStatus.Completed || booking.CheckOutDate <= today;
        if (!isFinishedStay)
        {
            return BadRequest(new { error = "Reviews can be submitted after checkout." });
        }

        var alreadyReviewed = await db.Reviews
            .AsNoTracking()
            .AnyAsync(x => x.BookingId == request.BookingId, cancellationToken);

        if (alreadyReviewed)
        {
            return Conflict(new { error = "Review already exists for this booking." });
        }

        var review = new Review
        {
            ListingId = booking.ListingId,
            BookingId = booking.Id,
            AuthorId = userId,
            Rating = request.Rating,
            Title = request.Title?.Trim(),
            Comment = request.Comment.Trim()
        };

        db.Reviews.Add(review);

        var updatableBooking = await db.Bookings.FirstOrDefaultAsync(x => x.Id == booking.Id, cancellationToken);
        if (updatableBooking is not null && updatableBooking.Status == BookingStatus.Confirmed)
        {
            updatableBooking.Status = BookingStatus.Completed;
            updatableBooking.UpdatedAtUtc = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);

        var created = await db.Reviews
            .AsNoTracking()
            .Include(x => x.Author)
            .FirstAsync(x => x.Id == review.Id, cancellationToken);

        return CreatedAtAction(nameof(GetByListing), new { listingId = review.ListingId }, created.ToReviewResponse());
    }

    [HttpGet("listing/{listingId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<ReviewResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByListing(Guid listingId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : pageSize > 100 ? 100 : pageSize;

        var query = db.Reviews
            .AsNoTracking()
            .Include(x => x.Author)
            .Where(x => x.ListingId == listingId)
            .OrderByDescending(x => x.CreatedAtUtc);

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

        var reviews = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<ReviewResponse>
        {
            Items = reviews.Select(x => x.ToReviewResponse()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var review = await db.Reviews.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (review is null)
        {
            return NotFound();
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (review.AuthorId != userId && !isAdmin)
        {
            return Forbid();
        }

        db.Reviews.Remove(review);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
