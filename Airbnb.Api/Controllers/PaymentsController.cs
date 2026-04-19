using Airbnb.Api.Data;
using Airbnb.Api.DTOs.Common;
using Airbnb.Api.DTOs.Payments;
using Airbnb.Api.Mapping;
using Airbnb.Api.Models.Entities;
using Airbnb.Api.Models.Enums;
using Airbnb.Api.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Controllers;

[Route("api/payments")]
[Authorize]
public class PaymentsController(AppDbContext db, IUserContext userContext) : BaseApiController
{
    [HttpPost]
    [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreatePaymentRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var booking = await db.Bookings
            .Include(x => x.Listing)
            .Include(x => x.Payment)
            .FirstOrDefaultAsync(x => x.Id == request.BookingId, cancellationToken);

        if (booking is null)
        {
            return NotFound(new { error = "Booking not found." });
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (booking.GuestId != userId && !isAdmin)
        {
            return Forbid();
        }

        if (booking.Status is BookingStatus.CancelledByGuest or BookingStatus.CancelledByHost)
        {
            return BadRequest(new { error = "Cannot create a payment for a cancelled booking." });
        }

        if (booking.Payment is not null)
        {
            return Conflict(booking.Payment.ToPaymentResponse());
        }

        var payment = new Payment
        {
            BookingId = booking.Id,
            Amount = booking.TotalPrice,
            Currency = "USD",
            Provider = "MockGateway",
            Status = PaymentStatus.Pending,
            TransactionReference = $"INIT-{Guid.NewGuid():N}"[..16]
        };

        db.Payments.Add(payment);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment.ToPaymentResponse());
    }

    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdatePaymentStatusRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var payment = await db.Payments
            .Include(x => x.Booking)
                .ThenInclude(x => x.Listing)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (payment is null)
        {
            return NotFound();
        }

        var role = userContext.Role;
        var isAdmin = string.Equals(role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        var isGuest = payment.Booking.GuestId == userId;

        if (!isAdmin && !isGuest)
        {
            return Forbid();
        }

        if (!isAdmin && request.Status is PaymentStatus.Refunded)
        {
            return BadRequest(new { error = "Only admins can issue refunds." });
        }

        if (request.Status == PaymentStatus.Paid)
        {
            payment.PaidAtUtc = DateTime.UtcNow;
            payment.TransactionReference ??= $"PAID-{Guid.NewGuid():N}"[..16];

            if (payment.Booking.Status == BookingStatus.Pending)
            {
                payment.Booking.Status = BookingStatus.Confirmed;
                payment.Booking.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        if (request.Status == PaymentStatus.Refunded)
        {
            payment.Booking.Status = BookingStatus.CancelledByGuest;
            payment.Booking.UpdatedAtUtc = DateTime.UtcNow;
        }

        payment.Status = request.Status;
        payment.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return Ok(payment.ToPaymentResponse());
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PaymentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMine([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : pageSize > 100 ? 100 : pageSize;

        var role = userContext.Role;

        var query = db.Payments
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Booking)
                .ThenInclude(x => x.Listing)
            .AsQueryable();

        if (string.Equals(role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            // Admin sees all payments.
        }
        else if (string.Equals(role, UserRole.Host.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.Booking.Listing.HostId == userId);
        }
        else
        {
            query = query.Where(x => x.Booking.GuestId == userId);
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

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var payment = await db.Payments
            .AsNoTracking()
            .Include(x => x.Booking)
                .ThenInclude(x => x.Listing)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (payment is null)
        {
            return NotFound();
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        var isGuest = payment.Booking.GuestId == userId;
        var isHost = payment.Booking.Listing.HostId == userId;

        if (!isAdmin && !isGuest && !isHost)
        {
            return Forbid();
        }

        return Ok(payment.ToPaymentResponse());
    }
}
