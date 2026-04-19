using Airbnb.Api.Data;
using Airbnb.Api.DTOs.Messages;
using Airbnb.Api.Mapping;
using Airbnb.Api.Models.Enums;
using Airbnb.Api.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Controllers;

[Route("api/messages")]
[Authorize]
public class MessagesController(AppDbContext db, IUserContext userContext) : BaseApiController
{
    [HttpPost]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Send([FromBody] SendMessageRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var booking = await db.Bookings
            .AsNoTracking()
            .Include(x => x.Listing)
                .ThenInclude(x => x.Host)
            .Include(x => x.Guest)
            .FirstOrDefaultAsync(x => x.Id == request.BookingId, cancellationToken);

        if (booking is null)
        {
            return NotFound(new { error = "Booking not found." });
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        var isParticipant = userId == booking.GuestId || userId == booking.Listing.HostId;
        if (!isParticipant && !isAdmin)
        {
            return Forbid();
        }

        var validReceiver = request.ReceiverId == booking.GuestId || request.ReceiverId == booking.Listing.HostId;
        if (!validReceiver || request.ReceiverId == userId)
        {
            return BadRequest(new { error = "Receiver must be the other booking participant." });
        }

        var message = new Airbnb.Api.Models.Entities.Message
        {
            BookingId = booking.Id,
            SenderId = userId,
            ReceiverId = request.ReceiverId,
            Body = request.Body.Trim(),
            IsRead = false
        };

        db.Messages.Add(message);
        await db.SaveChangesAsync(cancellationToken);

        var created = await db.Messages
            .AsNoTracking()
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .FirstAsync(x => x.Id == message.Id, cancellationToken);

        return CreatedAtAction(nameof(GetByBooking), new { bookingId = booking.Id }, created.ToMessageResponse());
    }

    [HttpGet("booking/{bookingId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyCollection<MessageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByBooking(Guid bookingId, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var booking = await db.Bookings
            .AsNoTracking()
            .Include(x => x.Listing)
            .FirstOrDefaultAsync(x => x.Id == bookingId, cancellationToken);

        if (booking is null)
        {
            return NotFound();
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (!isAdmin && booking.GuestId != userId && booking.Listing.HostId != userId)
        {
            return Forbid();
        }

        var unreadMessageIds = await db.Messages
            .Where(x => x.BookingId == bookingId && x.ReceiverId == userId && !x.IsRead)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (unreadMessageIds.Count > 0)
        {
            var unreadMessages = await db.Messages
                .Where(x => unreadMessageIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            unreadMessages.ForEach(x => x.IsRead = true);
            await db.SaveChangesAsync(cancellationToken);
        }

        var messages = await db.Messages
            .AsNoTracking()
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Where(x => x.BookingId == bookingId)
            .OrderBy(x => x.SentAtUtc)
            .ToListAsync(cancellationToken);

        return Ok(messages.Select(x => x.ToMessageResponse()).ToList());
    }

    [HttpGet("inbox")]
    [ProducesResponseType(typeof(IReadOnlyCollection<InboxItemResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Inbox(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var messages = await db.Messages
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Sender)
            .Include(x => x.Receiver)
            .Include(x => x.Booking)
                .ThenInclude(x => x.Listing)
            .Where(x => x.SenderId == userId || x.ReceiverId == userId)
            .OrderByDescending(x => x.SentAtUtc)
            .ToListAsync(cancellationToken);

        var inboxItems = messages
            .GroupBy(x => x.BookingId)
            .Select(group =>
            {
                var latest = group.OrderByDescending(x => x.SentAtUtc).First();
                var counterparty = latest.SenderId == userId ? latest.Receiver : latest.Sender;
                var unreadCount = group.Count(x => x.ReceiverId == userId && !x.IsRead);

                return new InboxItemResponse
                {
                    BookingId = latest.BookingId,
                    ListingId = latest.Booking.ListingId,
                    ListingTitle = latest.Booking.Listing.Title,
                    CounterpartyId = counterparty.Id,
                    CounterpartyName = $"{counterparty.FirstName} {counterparty.LastName}",
                    CounterpartyAvatar = counterparty.ProfileImageUrl,
                    LastMessage = latest.Body,
                    LastMessageAtUtc = latest.SentAtUtc,
                    UnreadCount = unreadCount
                };
            })
            .OrderByDescending(x => x.LastMessageAtUtc)
            .ToList();

        return Ok(inboxItems);
    }

    [HttpGet("unread-count")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var count = await db.Messages
            .AsNoTracking()
            .CountAsync(x => x.ReceiverId == userId && !x.IsRead, cancellationToken);

        return Ok(new { unreadCount = count });
    }

    [HttpPatch("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var message = await db.Messages.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (message is null)
        {
            return NotFound();
        }

        if (message.ReceiverId != userId)
        {
            return Forbid();
        }

        message.IsRead = true;
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
