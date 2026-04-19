using Airbnb.Api.Data;
using Airbnb.Api.DTOs.Bookings;
using Airbnb.Api.DTOs.Common;
using Airbnb.Api.DTOs.Listings;
using Airbnb.Api.DTOs.Payments;
using Airbnb.Api.DTOs.Users;
using Airbnb.Api.Mapping;
using Airbnb.Api.Models.Enums;
using Airbnb.Api.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Controllers;

[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController(AppDbContext db, IUserContext userContext) : BaseApiController
{
    [HttpGet("dashboard")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var last30 = now.AddDays(-30);

        var usersCount = await db.Users.CountAsync(cancellationToken);
        var activeHosts = await db.Users.CountAsync(x => x.Role == UserRole.Host && x.IsActive, cancellationToken);
        var listingsCount = await db.Listings.CountAsync(cancellationToken);
        var publishedListings = await db.Listings.CountAsync(x => x.Status == ListingStatus.Published, cancellationToken);
        var bookingsCount = await db.Bookings.CountAsync(cancellationToken);
        var bookingsLast30 = await db.Bookings.CountAsync(x => x.CreatedAtUtc >= last30, cancellationToken);
        var pendingBookings = await db.Bookings.CountAsync(x => x.Status == BookingStatus.Pending, cancellationToken);
        var confirmedBookings = await db.Bookings.CountAsync(x => x.Status == BookingStatus.Confirmed, cancellationToken);
        var revenuePaid = await db.Payments
            .Where(x => x.Status == PaymentStatus.Paid)
            .Select(x => (decimal?)x.Amount)
            .SumAsync(cancellationToken) ?? 0m;

        return Ok(new
        {
            UsersCount = usersCount,
            ActiveHosts = activeHosts,
            ListingsCount = listingsCount,
            PublishedListings = publishedListings,
            BookingsCount = bookingsCount,
            BookingsLast30 = bookingsLast30,
            PendingBookings = pendingBookings,
            ConfirmedBookings = confirmedBookings,
            RevenuePaid = revenuePaid
        });
    }

    [HttpGet("users")]
    [ProducesResponseType(typeof(PagedResult<UserProfileResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Users([FromQuery] string? search, [FromQuery] UserRole? role, [FromQuery] bool? isActive, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : pageSize > 100 ? 100 : pageSize;

        var query = db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.Email.Contains(term) ||
                x.FirstName.Contains(term) ||
                x.LastName.Contains(term));
        }

        if (role.HasValue)
        {
            query = query.Where(x => x.Role == role.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        query = query.OrderByDescending(x => x.CreatedAtUtc);

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

        var users = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<UserProfileResponse>
        {
            Items = users.Select(x => x.ToUserProfileResponse()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }

    [HttpPatch("users/{id:guid}/active/{active:bool}")]
    public async Task<IActionResult> SetUserActive(Guid id, bool active, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        user.IsActive = active;
        user.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return Ok(user.ToUserProfileResponse());
    }

    [HttpDelete("users/{id:guid}")]
    public async Task<IActionResult> DeleteHost(Guid id, CancellationToken cancellationToken)
    {
        if (userContext.UserId == id)
        {
            return BadRequest(new { error = "Admin cannot delete their own account." });
        }

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (user is null)
        {
            return NotFound(new { error = "User not found." });
        }

        if (user.Role != UserRole.Host)
        {
            return BadRequest(new { error = "Only host accounts can be deleted from this endpoint." });
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var deletedMessages = await db.Messages
            .Where(x => x.SenderId == id || x.ReceiverId == id)
            .ExecuteDeleteAsync(cancellationToken);

        var deletedReviews = await db.Reviews
            .Where(x => x.AuthorId == id)
            .ExecuteDeleteAsync(cancellationToken);

        var deletedWishlistItems = await db.WishlistItems
            .Where(x => x.UserId == id)
            .ExecuteDeleteAsync(cancellationToken);

        var deletedGuestBookings = await db.Bookings
            .Where(x => x.GuestId == id)
            .ExecuteDeleteAsync(cancellationToken);

        var deletedHostedListings = await db.Listings
            .Where(x => x.HostId == id)
            .ExecuteDeleteAsync(cancellationToken);

        var deletedUsers = await db.Users
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedUsers == 0)
        {
            await transaction.RollbackAsync(cancellationToken);
            return NotFound(new { error = "User not found." });
        }

        await transaction.CommitAsync(cancellationToken);

        return Ok(new
        {
            deletedUserId = id,
            deletedHostedListings,
            deletedGuestBookings,
            deletedMessages,
            deletedReviews,
            deletedWishlistItems
        });
    }

    [HttpGet("listings")]
    [ProducesResponseType(typeof(PagedResult<ListingResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listings([FromQuery] ListingStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : pageSize > 100 ? 100 : pageSize;

        var query = db.Listings
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Host)
            .Include(x => x.Reviews)
            .Include(x => x.Photos)
            .Include(x => x.ListingAmenities)
                .ThenInclude(x => x.Amenity)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        query = query.OrderByDescending(x => x.CreatedAtUtc);

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

        var listings = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<ListingResponse>
        {
            Items = listings.Select(x => x.ToListingResponse()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }

    [HttpPatch("listings/{id:guid}/status/{status}")]
    public async Task<IActionResult> SetListingStatus(Guid id, ListingStatus status, CancellationToken cancellationToken)
    {
        var listing = await db.Listings.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (listing is null)
        {
            return NotFound();
        }

        listing.Status = status;
        listing.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { listing.Id, listing.Status, listing.UpdatedAtUtc });
    }

    [HttpGet("bookings")]
    [ProducesResponseType(typeof(PagedResult<BookingResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Bookings([FromQuery] BookingStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : pageSize > 100 ? 100 : pageSize;

        var query = db.Bookings
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Guest)
            .Include(x => x.Listing)
                .ThenInclude(x => x.Host)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        query = query.OrderByDescending(x => x.CreatedAtUtc);

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

        var bookings = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<BookingResponse>
        {
            Items = bookings.Select(x => x.ToBookingResponse()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }

    [HttpGet("payments")]
    [ProducesResponseType(typeof(PagedResult<PaymentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Payments([FromQuery] PaymentStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : pageSize > 100 ? 100 : pageSize;

        var query = db.Payments
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        query = query.OrderByDescending(x => x.CreatedAtUtc);

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

        var payments = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<PaymentResponse>
        {
            Items = payments.Select(x => x.ToPaymentResponse()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }
}
