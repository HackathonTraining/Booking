using Airbnb.Api.DTOs.Bookings;
using Airbnb.Api.DTOs.Listings;
using Airbnb.Api.DTOs.Messages;
using Airbnb.Api.DTOs.Payments;
using Airbnb.Api.DTOs.Reviews;
using Airbnb.Api.DTOs.Users;
using Airbnb.Api.DTOs.Wishlist;
using Airbnb.Api.Models.Entities;

namespace Airbnb.Api.Mapping;

public static class ApiMappings
{
    public static UserProfileResponse ToUserProfileResponse(this User user)
    {
        return new UserProfileResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Bio = user.Bio,
            ProfileImageUrl = user.ProfileImageUrl,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAtUtc = user.CreatedAtUtc
        };
    }

    public static AmenityResponse ToAmenityResponse(this Amenity amenity)
    {
        return new AmenityResponse
        {
            Id = amenity.Id,
            Name = amenity.Name,
            Category = amenity.Category,
            IsCore = amenity.IsCore
        };
    }

    public static ListingResponse ToListingResponse(this Listing listing)
    {
        var reviews = listing.Reviews.ToList();
        var averageRating = reviews.Count == 0 ? 0 : reviews.Average(x => x.Rating);

        return new ListingResponse
        {
            Id = listing.Id,
            Title = listing.Title,
            Description = listing.Description,
            PropertyType = listing.PropertyType,
            Country = listing.Country,
            City = listing.City,
            AddressLine = listing.AddressLine,
            Latitude = listing.Latitude,
            Longitude = listing.Longitude,
            MaxGuests = listing.MaxGuests,
            Bedrooms = listing.Bedrooms,
            Beds = listing.Beds,
            Bathrooms = listing.Bathrooms,
            PricePerNight = listing.PricePerNight,
            CleaningFee = listing.CleaningFee,
            ServiceFee = listing.ServiceFee,
            InstantBook = listing.InstantBook,
            Status = listing.Status,
            AverageRating = Math.Round(averageRating, 2),
            ReviewCount = reviews.Count,
            Host = new ListingHostResponse
            {
                Id = listing.Host.Id,
                FirstName = listing.Host.FirstName,
                LastName = listing.Host.LastName,
                ProfileImageUrl = listing.Host.ProfileImageUrl,
                Bio = listing.Host.Bio
            },
            Amenities = listing.ListingAmenities
                .Select(x => x.Amenity.ToAmenityResponse())
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Name)
                .ToList(),
            Photos = listing.Photos
                .OrderByDescending(x => x.IsPrimary)
                .ThenBy(x => x.DisplayOrder)
                .Select(x => new ListingPhotoResponse
                {
                    Id = x.Id,
                    Url = x.Url,
                    IsPrimary = x.IsPrimary,
                    DisplayOrder = x.DisplayOrder
                })
                .ToList(),
            CreatedAtUtc = listing.CreatedAtUtc
        };
    }

    public static BookingResponse ToBookingResponse(this Booking booking)
    {
        return new BookingResponse
        {
            Id = booking.Id,
            ListingId = booking.ListingId,
            ListingTitle = booking.Listing.Title,
            ListingCity = booking.Listing.City,
            GuestId = booking.GuestId,
            GuestFullName = $"{booking.Guest.FirstName} {booking.Guest.LastName}",
            HostId = booking.Listing.HostId,
            HostFullName = $"{booking.Listing.Host.FirstName} {booking.Listing.Host.LastName}",
            CheckInDate = booking.CheckInDate,
            CheckOutDate = booking.CheckOutDate,
            GuestsCount = booking.GuestsCount,
            NightlyRate = booking.NightlyRate,
            CleaningFee = booking.CleaningFee,
            ServiceFee = booking.ServiceFee,
            TotalPrice = booking.TotalPrice,
            SpecialRequests = booking.SpecialRequests,
            Status = booking.Status,
            CreatedAtUtc = booking.CreatedAtUtc
        };
    }

    public static ReviewResponse ToReviewResponse(this Review review)
    {
        return new ReviewResponse
        {
            Id = review.Id,
            ListingId = review.ListingId,
            BookingId = review.BookingId,
            AuthorId = review.AuthorId,
            AuthorName = $"{review.Author.FirstName} {review.Author.LastName}",
            AuthorAvatar = review.Author.ProfileImageUrl,
            Rating = review.Rating,
            Title = review.Title,
            Comment = review.Comment,
            CreatedAtUtc = review.CreatedAtUtc
        };
    }

    public static WishlistItemResponse ToWishlistItemResponse(this WishlistItem item)
    {
        return new WishlistItemResponse
        {
            Id = item.Id,
            ListingId = item.ListingId,
            ListingTitle = item.Listing.Title,
            ListingCity = item.Listing.City,
            PricePerNight = item.Listing.PricePerNight,
            PrimaryPhotoUrl = item.Listing.Photos
                .OrderByDescending(x => x.IsPrimary)
                .ThenBy(x => x.DisplayOrder)
                .Select(x => x.Url)
                .FirstOrDefault(),
            CreatedAtUtc = item.CreatedAtUtc
        };
    }

    public static MessageResponse ToMessageResponse(this Message message)
    {
        return new MessageResponse
        {
            Id = message.Id,
            BookingId = message.BookingId,
            SenderId = message.SenderId,
            SenderName = $"{message.Sender.FirstName} {message.Sender.LastName}",
            ReceiverId = message.ReceiverId,
            ReceiverName = $"{message.Receiver.FirstName} {message.Receiver.LastName}",
            Body = message.Body,
            IsRead = message.IsRead,
            SentAtUtc = message.SentAtUtc
        };
    }

    public static PaymentResponse ToPaymentResponse(this Payment payment)
    {
        return new PaymentResponse
        {
            Id = payment.Id,
            BookingId = payment.BookingId,
            Amount = payment.Amount,
            Currency = payment.Currency,
            Provider = payment.Provider,
            TransactionReference = payment.TransactionReference,
            Status = payment.Status,
            CreatedAtUtc = payment.CreatedAtUtc,
            PaidAtUtc = payment.PaidAtUtc
        };
    }
}
