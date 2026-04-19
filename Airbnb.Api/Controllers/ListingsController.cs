using Airbnb.Api.Data;
using Airbnb.Api.DTOs.Common;
using Airbnb.Api.DTOs.Listings;
using Airbnb.Api.Mapping;
using Airbnb.Api.Models.Entities;
using Airbnb.Api.Models.Enums;
using Airbnb.Api.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Controllers;

[Route("api/listings")]
public class ListingsController(AppDbContext db, IUserContext userContext) : BaseApiController
{
    [HttpGet("amenities")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyCollection<AmenityResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAmenities(CancellationToken cancellationToken)
    {
        var amenities = await db.Amenities
            .AsNoTracking()
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Name)
            .Select(x => x.ToAmenityResponse())
            .ToListAsync(cancellationToken);

        return Ok(amenities);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<ListingResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] ListingSearchQuery query, CancellationToken cancellationToken)
    {
        if ((query.CheckInDate is null) != (query.CheckOutDate is null))
        {
            return BadRequest(new { error = "Both checkInDate and checkOutDate are required together." });
        }

        if (query.CheckInDate is not null && query.CheckOutDate is not null && query.CheckInDate >= query.CheckOutDate)
        {
            return BadRequest(new { error = "checkOutDate must be after checkInDate." });
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);

        var listingQuery = db.Listings
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Host)
            .Include(x => x.Reviews)
            .Include(x => x.Photos)
            .Include(x => x.ListingAmenities)
                .ThenInclude(x => x.Amenity)
            .AsQueryable();

        if (query.Status.HasValue && isAdmin)
        {
            listingQuery = listingQuery.Where(x => x.Status == query.Status.Value);
        }
        else
        {
            listingQuery = listingQuery.Where(x => x.Status == ListingStatus.Published);
        }

        if (!string.IsNullOrWhiteSpace(query.Country))
        {
            var country = query.Country.Trim();
            listingQuery = listingQuery.Where(x => x.Country.Contains(country));
        }

        if (!string.IsNullOrWhiteSpace(query.City))
        {
            var city = query.City.Trim();
            listingQuery = listingQuery.Where(x => x.City.Contains(city));
        }

        if (query.GuestsCount.HasValue)
        {
            listingQuery = listingQuery.Where(x => x.MaxGuests >= query.GuestsCount.Value);
        }

        if (query.MinPricePerNight.HasValue)
        {
            listingQuery = listingQuery.Where(x => x.PricePerNight >= query.MinPricePerNight.Value);
        }

        if (query.MaxPricePerNight.HasValue)
        {
            listingQuery = listingQuery.Where(x => x.PricePerNight <= query.MaxPricePerNight.Value);
        }

        if (query.InstantBook.HasValue)
        {
            listingQuery = listingQuery.Where(x => x.InstantBook == query.InstantBook.Value);
        }

        foreach (var amenityId in query.AmenityIds.Distinct())
        {
            listingQuery = listingQuery.Where(x => x.ListingAmenities.Any(a => a.AmenityId == amenityId));
        }

        if (query.CheckInDate is not null && query.CheckOutDate is not null)
        {
            var checkIn = query.CheckInDate.Value;
            var checkOut = query.CheckOutDate.Value;

            listingQuery = listingQuery.Where(x =>
                !x.Bookings.Any(b =>
                    (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed) &&
                    checkIn < b.CheckOutDate &&
                    b.CheckInDate < checkOut) &&
                !x.AvailabilityBlocks.Any(block =>
                    checkIn < block.EndDate &&
                    block.StartDate < checkOut));
        }

        listingQuery = ApplySorting(listingQuery, query.SortBy, query.Descending);

        var totalCount = await listingQuery.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)query.PageSize));

        var listings = await listingQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        var mapped = listings.Select(x => x.ToListingResponse()).ToList();

        return Ok(new PagedResult<ListingResponse>
        {
            Items = mapped,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var listing = await db.Listings
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Host)
            .Include(x => x.Reviews)
            .Include(x => x.Photos)
            .Include(x => x.ListingAmenities)
                .ThenInclude(x => x.Amenity)
            .Include(x => x.AvailabilityBlocks)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (listing is null)
        {
            return NotFound();
        }

        var isOwner = userContext.UserId == listing.HostId;
        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (listing.Status != ListingStatus.Published && !isOwner && !isAdmin)
        {
            return NotFound();
        }

        var isWishlisted = false;
        if (userContext.UserId is { } currentUserId)
        {
            isWishlisted = await db.WishlistItems
                .AsNoTracking()
                .AnyAsync(x => x.UserId == currentUserId && x.ListingId == listing.Id, cancellationToken);
        }

        return Ok(new
        {
            Listing = listing.ToListingResponse(),
            IsWishlisted = isWishlisted,
            AvailabilityBlocks = listing.AvailabilityBlocks
                .OrderBy(x => x.StartDate)
                .Select(x => new
                {
                    x.Id,
                    x.StartDate,
                    x.EndDate,
                    x.Reason
                })
        });
    }

    [HttpPost]
    [Authorize(Roles = "Host,Admin")]
    [ProducesResponseType(typeof(ListingResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateListingRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var error = ValidateDateRanges(request.AvailabilityBlocks.Select(x => (x.StartDate, x.EndDate)).ToList());
        if (error is not null)
        {
            return BadRequest(new { error });
        }

        var amenityIds = request.AmenityIds.Distinct().ToList();
        var existingAmenityIds = await db.Amenities
            .AsNoTracking()
            .Where(x => amenityIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (existingAmenityIds.Count != amenityIds.Count)
        {
            return BadRequest(new { error = "One or more amenity ids are invalid." });
        }

        NormalizePrimaryPhoto(request.Photos);

        var listing = new Listing
        {
            HostId = userId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            PropertyType = request.PropertyType.Trim(),
            Country = request.Country.Trim(),
            City = request.City.Trim(),
            AddressLine = request.AddressLine.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            MaxGuests = request.MaxGuests,
            Bedrooms = request.Bedrooms,
            Beds = request.Beds,
            Bathrooms = request.Bathrooms,
            PricePerNight = request.PricePerNight,
            CleaningFee = request.CleaningFee,
            ServiceFee = request.ServiceFee,
            InstantBook = request.InstantBook,
            Status = ListingStatus.Published
        };

        foreach (var amenityId in amenityIds)
        {
            listing.ListingAmenities.Add(new ListingAmenity
            {
                ListingId = listing.Id,
                AmenityId = amenityId
            });
        }

        foreach (var photo in request.Photos)
        {
            listing.Photos.Add(new ListingPhoto
            {
                ListingId = listing.Id,
                Url = photo.Url.Trim(),
                IsPrimary = photo.IsPrimary,
                DisplayOrder = photo.DisplayOrder
            });
        }

        foreach (var block in request.AvailabilityBlocks)
        {
            listing.AvailabilityBlocks.Add(new AvailabilityBlock
            {
                ListingId = listing.Id,
                StartDate = block.StartDate,
                EndDate = block.EndDate,
                Reason = block.Reason?.Trim()
            });
        }

        db.Listings.Add(listing);
        await db.SaveChangesAsync(cancellationToken);

        var created = await LoadListingGraphById(listing.Id, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = listing.Id }, created!.ToListingResponse());
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Host,Admin")]
    [ProducesResponseType(typeof(ListingResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateListingRequest request, CancellationToken cancellationToken)
    {
        var listing = await db.Listings
            .Include(x => x.Host)
            .Include(x => x.Reviews)
            .Include(x => x.Photos)
            .Include(x => x.ListingAmenities)
                .ThenInclude(x => x.Amenity)
            .Include(x => x.AvailabilityBlocks)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (listing is null)
        {
            return NotFound();
        }

        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (listing.HostId != userId && !isAdmin)
        {
            return Forbid();
        }

        var error = ValidateDateRanges(request.AvailabilityBlocks.Select(x => (x.StartDate, x.EndDate)).ToList());
        if (error is not null)
        {
            return BadRequest(new { error });
        }

        var amenityIds = request.AmenityIds.Distinct().ToList();
        var existingAmenityIds = await db.Amenities
            .AsNoTracking()
            .Where(x => amenityIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (existingAmenityIds.Count != amenityIds.Count)
        {
            return BadRequest(new { error = "One or more amenity ids are invalid." });
        }

        NormalizePrimaryPhoto(request.Photos);

        listing.Title = request.Title.Trim();
        listing.Description = request.Description.Trim();
        listing.PropertyType = request.PropertyType.Trim();
        listing.Country = request.Country.Trim();
        listing.City = request.City.Trim();
        listing.AddressLine = request.AddressLine.Trim();
        listing.Latitude = request.Latitude;
        listing.Longitude = request.Longitude;
        listing.MaxGuests = request.MaxGuests;
        listing.Bedrooms = request.Bedrooms;
        listing.Beds = request.Beds;
        listing.Bathrooms = request.Bathrooms;
        listing.PricePerNight = request.PricePerNight;
        listing.CleaningFee = request.CleaningFee;
        listing.ServiceFee = request.ServiceFee;
        listing.InstantBook = request.InstantBook;
        listing.UpdatedAtUtc = DateTime.UtcNow;

        db.ListingAmenities.RemoveRange(listing.ListingAmenities);
        db.ListingPhotos.RemoveRange(listing.Photos);
        db.AvailabilityBlocks.RemoveRange(listing.AvailabilityBlocks);

        listing.ListingAmenities.Clear();
        listing.Photos.Clear();
        listing.AvailabilityBlocks.Clear();

        foreach (var amenityId in amenityIds)
        {
            listing.ListingAmenities.Add(new ListingAmenity
            {
                ListingId = listing.Id,
                AmenityId = amenityId
            });
        }

        foreach (var photo in request.Photos)
        {
            listing.Photos.Add(new ListingPhoto
            {
                ListingId = listing.Id,
                Url = photo.Url.Trim(),
                IsPrimary = photo.IsPrimary,
                DisplayOrder = photo.DisplayOrder
            });
        }

        foreach (var block in request.AvailabilityBlocks)
        {
            listing.AvailabilityBlocks.Add(new AvailabilityBlock
            {
                ListingId = listing.Id,
                StartDate = block.StartDate,
                EndDate = block.EndDate,
                Reason = block.Reason?.Trim()
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        var updated = await LoadListingGraphById(listing.Id, cancellationToken);
        return Ok(updated!.ToListingResponse());
    }

    [HttpPatch("{id:guid}/status/{status}")]
    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> UpdateStatus(Guid id, ListingStatus status, CancellationToken cancellationToken)
    {
        var listing = await db.Listings.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (listing is null)
        {
            return NotFound();
        }

        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (listing.HostId != userId && !isAdmin)
        {
            return Forbid();
        }

        if (!isAdmin && status == ListingStatus.Suspended)
        {
            return BadRequest(new { error = "Only admin can suspend listings." });
        }

        listing.Status = status;
        listing.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new { listing.Id, listing.Status, listing.UpdatedAtUtc });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken)
    {
        var listing = await db.Listings.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (listing is null)
        {
            return NotFound();
        }

        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var isAdmin = string.Equals(userContext.Role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
        if (listing.HostId != userId && !isAdmin)
        {
            return Forbid();
        }

        listing.Status = ListingStatus.Archived;
        listing.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:guid}/availability/check")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AvailabilityCheckResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckAvailability(Guid id, [FromBody] AvailabilityCheckRequest request, CancellationToken cancellationToken)
    {
        if (request.CheckInDate >= request.CheckOutDate)
        {
            return BadRequest(new { error = "checkOutDate must be after checkInDate." });
        }

        var listing = await db.Listings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (listing is null || listing.Status != ListingStatus.Published)
        {
            return NotFound();
        }

        if (request.GuestsCount > listing.MaxGuests)
        {
            return Ok(new AvailabilityCheckResponse
            {
                IsAvailable = false,
                Reason = "Guest count exceeds max guests for this listing."
            });
        }

        var hasBookingConflict = await db.Bookings
            .AsNoTracking()
            .AnyAsync(b =>
                b.ListingId == listing.Id &&
                (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed) &&
                request.CheckInDate < b.CheckOutDate &&
                b.CheckInDate < request.CheckOutDate,
                cancellationToken);

        if (hasBookingConflict)
        {
            return Ok(new AvailabilityCheckResponse
            {
                IsAvailable = false,
                Reason = "Listing is already booked for those dates."
            });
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
            return Ok(new AvailabilityCheckResponse
            {
                IsAvailable = false,
                Reason = "Listing is unavailable for those dates."
            });
        }

        var nights = request.CheckOutDate.DayNumber - request.CheckInDate.DayNumber;
        var estimated = nights * listing.PricePerNight + listing.CleaningFee + listing.ServiceFee;

        return Ok(new AvailabilityCheckResponse
        {
            IsAvailable = true,
            Nights = nights,
            EstimatedTotalPrice = estimated
        });
    }

    private static IQueryable<Listing> ApplySorting(IQueryable<Listing> query, string sortBy, bool desc)
    {
        return sortBy.Trim().ToLowerInvariant() switch
        {
            "price" => desc ? query.OrderByDescending(x => x.PricePerNight) : query.OrderBy(x => x.PricePerNight),
            "newest" => desc ? query.OrderByDescending(x => x.CreatedAtUtc) : query.OrderBy(x => x.CreatedAtUtc),
            "rating" => desc
                ? query.OrderByDescending(x => x.Reviews.Select(r => (double?)r.Rating).Average() ?? 0)
                : query.OrderBy(x => x.Reviews.Select(r => (double?)r.Rating).Average() ?? 0),
            _ => query
                .OrderByDescending(x => x.InstantBook)
                .ThenByDescending(x => x.Reviews.Select(r => (double?)r.Rating).Average() ?? 0)
                .ThenByDescending(x => x.Reviews.Count)
        };
    }

    private async Task<Listing?> LoadListingGraphById(Guid id, CancellationToken cancellationToken)
    {
        return await db.Listings
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Host)
            .Include(x => x.Reviews)
            .Include(x => x.Photos)
            .Include(x => x.ListingAmenities)
                .ThenInclude(x => x.Amenity)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    private static string? ValidateDateRanges(List<(DateOnly StartDate, DateOnly EndDate)> ranges)
    {
        foreach (var range in ranges)
        {
            if (range.StartDate >= range.EndDate)
            {
                return "All availability blocks must have startDate before endDate.";
            }
        }

        return null;
    }

    private static void NormalizePrimaryPhoto(List<ListingPhotoInput> photos)
    {
        if (photos.Count == 0)
        {
            return;
        }

        var primaryCount = photos.Count(x => x.IsPrimary);
        if (primaryCount == 0)
        {
            photos[0].IsPrimary = true;
            return;
        }

        if (primaryCount > 1)
        {
            var first = true;
            foreach (var photo in photos)
            {
                if (!photo.IsPrimary)
                {
                    continue;
                }

                if (first)
                {
                    first = false;
                    continue;
                }

                photo.IsPrimary = false;
            }
        }
    }
}
