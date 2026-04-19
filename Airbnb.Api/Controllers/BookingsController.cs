using Airbnb.Api.Data;
using Airbnb.Api.DTOs.Bookings;
using Airbnb.Api.DTOs.Common;
using Airbnb.Api.Mapping;
using Airbnb.Api.Models.Entities;
using Airbnb.Api.Models.Enums;
using Airbnb.Api.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Controllers;

[Route("api/bookings")]
[Authorize]
public class BookingsController(AppDbContext db, IUserContext userContext) : BaseApiController
{
    [HttpPost]
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        if (request.CheckInDate >= request.CheckOutDate)
        {
            return BadRequest(new { error = "checkOutDate must be after checkInDate." });
        }

        var listing = await db.Listings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.ListingId, cancellationToken);

        if (listing is null || listing.Status != ListingStatus.Published)
        {
            return NotFound(new { error = "Listing not found." });
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (!isAdmin && listing.HostId == userId)
        {
            return BadRequest(new { error = "Hosts cannot book their own listing." });
        }

        if (request.GuestsCount > listing.MaxGuests)
        {
            return BadRequest(new { error = "Guest count exceeds max guests for this listing." });
        }

        var hasBookingConflict = await db.Bookings
            .AsNoTracking()
            .AnyAsync(x =>
                x.ListingId == listing.Id &&
                (x.Status == BookingStatus.Pending || x.Status == BookingStatus.Confirmed) &&
                request.CheckInDate < x.CheckOutDate &&
                x.CheckInDate < request.CheckOutDate,
                cancellationToken);

        if (hasBookingConflict)
        {
            return Conflict(new { error = "Listing is already booked for the selected dates." });
        }

        var hasBlockConflict = await db.AvailabilityBlocks
            .AsNoTracking()
            .AnyAsync(x =>
                x.ListingId == listing.Id &&
                request.CheckInDate < x.EndDate &&
                x.StartDate < request.CheckOutDate,
                cancellationToken);

        if (hasBlockConflict)
        {
            return Conflict(new { error = "Listing is unavailable for the selected dates." });
        }

        var nights = request.CheckOutDate.DayNumber - request.CheckInDate.DayNumber;
        var totalPrice = nights * listing.PricePerNight + listing.CleaningFee + listing.ServiceFee;

        var booking = new Booking
        {
            ListingId = listing.Id,
            GuestId = userId,
            CheckInDate = request.CheckInDate,
            CheckOutDate = request.CheckOutDate,
            GuestsCount = request.GuestsCount,
            NightlyRate = listing.PricePerNight,
            CleaningFee = listing.CleaningFee,
            ServiceFee = listing.ServiceFee,
            TotalPrice = totalPrice,
            SpecialRequests = request.SpecialRequests?.Trim(),
            Status = listing.InstantBook ? BookingStatus.Confirmed : BookingStatus.Pending
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync(cancellationToken);

        var created = await LoadBookingGraphById(booking.Id, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, created!.ToBookingResponse());
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<BookingResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMine(
        [FromQuery] BookingStatus? status,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : pageSize > 100 ? 100 : pageSize;

        var role = userContext.Role;

        var query = db.Bookings
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Guest)
            .Include(x => x.Listing)
                .ThenInclude(x => x.Host)
            .AsQueryable();

        if (string.Equals(role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            // Admin sees all bookings.
        }
        else if (string.Equals(role, UserRole.Host.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.Listing.HostId == userId);
        }
        else
        {
            query = query.Where(x => x.GuestId == userId);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(x => x.CheckInDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(x => x.CheckOutDate <= toDate.Value);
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

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var booking = await LoadBookingGraphById(id, cancellationToken);
        if (booking is null)
        {
            return NotFound();
        }

        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        if (!CanAccessBooking(userId, userContext.Role, booking))
        {
            return Forbid();
        }

        return Ok(booking.ToBookingResponse());
    }

    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateBookingStatusRequest request, CancellationToken cancellationToken)
    {
        var booking = await db.Bookings
            .Include(x => x.Guest)
            .Include(x => x.Payment)
            .Include(x => x.Listing)
                .ThenInclude(x => x.Host)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (booking is null)
        {
            return NotFound();
        }

        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var role = userContext.Role;
        var isAdmin = string.Equals(role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        var isGuest = booking.GuestId == userId;
        var isHost = booking.Listing.HostId == userId;

        if (!isAdmin && !isGuest && !isHost)
        {
            return Forbid();
        }

        if (!isAdmin)
        {
            if (isGuest)
            {
                if (request.Status != BookingStatus.CancelledByGuest)
                {
                    return BadRequest(new { error = "Guest can only cancel their booking." });
                }

                if (booking.Status is not BookingStatus.Pending and not BookingStatus.Confirmed)
                {
                    return BadRequest(new { error = "Booking cannot be cancelled in the current status." });
                }
            }

            if (isHost)
            {
                var allowedForHost = request.Status is BookingStatus.Confirmed or BookingStatus.CancelledByHost or BookingStatus.Completed;
                if (!allowedForHost)
                {
                    return BadRequest(new { error = "Host cannot set this booking status." });
                }
            }
        }

        if (request.Status == BookingStatus.Confirmed && booking.Status != BookingStatus.Pending)
        {
            return BadRequest(new { error = "Only pending bookings can be confirmed." });
        }

        if (request.Status is BookingStatus.CancelledByGuest or BookingStatus.CancelledByHost)
        {
            if (booking.Status is not BookingStatus.Pending and not BookingStatus.Confirmed)
            {
                return BadRequest(new { error = "Booking cannot be cancelled in the current status." });
            }
        }

        if (request.Status == BookingStatus.Completed)
        {
            if (booking.Status != BookingStatus.Confirmed)
            {
                return BadRequest(new { error = "Only confirmed bookings can be completed." });
            }

            if (booking.CheckOutDate > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return BadRequest(new { error = "Booking cannot be completed before checkout date." });
            }
        }

        booking.Status = request.Status;
        booking.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        var updated = await LoadBookingGraphById(booking.Id, cancellationToken);
        return Ok(updated!.ToBookingResponse());
    }

    [HttpGet("listings/{listingId:guid}/calendar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListingCalendar(Guid listingId, [FromQuery] DateOnly? fromDate, [FromQuery] DateOnly? toDate, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var listing = await db.Listings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == listingId, cancellationToken);

        if (listing is null)
        {
            return NotFound();
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (!isAdmin && listing.HostId != userId)
        {
            return Forbid();
        }

        var bookingsQuery = db.Bookings
            .AsNoTracking()
            .Where(x =>
                x.ListingId == listingId &&
                (x.Status == BookingStatus.Pending || x.Status == BookingStatus.Confirmed));

        var blocksQuery = db.AvailabilityBlocks
            .AsNoTracking()
            .Where(x => x.ListingId == listingId);

        if (fromDate.HasValue)
        {
            bookingsQuery = bookingsQuery.Where(x => x.CheckOutDate >= fromDate.Value);
            blocksQuery = blocksQuery.Where(x => x.EndDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            bookingsQuery = bookingsQuery.Where(x => x.CheckInDate <= toDate.Value);
            blocksQuery = blocksQuery.Where(x => x.StartDate <= toDate.Value);
        }

        var bookings = await bookingsQuery
            .OrderBy(x => x.CheckInDate)
            .Select(x => new
            {
                x.Id,
                x.CheckInDate,
                x.CheckOutDate,
                x.Status,
                x.GuestId,
                x.GuestsCount
            })
            .ToListAsync(cancellationToken);

        var blocks = await blocksQuery
            .OrderBy(x => x.StartDate)
            .Select(x => new
            {
                x.Id,
                x.StartDate,
                x.EndDate,
                x.Reason
            })
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            listing.Id,
            listing.Title,
            Bookings = bookings,
            Blocks = blocks
        });
    }

    private async Task<Booking?> LoadBookingGraphById(Guid id, CancellationToken cancellationToken)
    {
        return await db.Bookings
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Guest)
            .Include(x => x.Listing)
                .ThenInclude(x => x.Host)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    private static bool CanAccessBooking(Guid userId, string? role, Booking booking)
    {
        if (string.Equals(role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return booking.GuestId == userId || booking.Listing.HostId == userId;
    }
}
