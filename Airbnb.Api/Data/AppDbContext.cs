using Airbnb.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<ListingAmenity> ListingAmenities => Set<ListingAmenity>();
    public DbSet<ListingPhoto> ListingPhotos => Set<ListingPhoto>();
    public DbSet<AvailabilityBlock> AvailabilityBlocks => Set<AvailabilityBlock>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Email).HasMaxLength(256);
            entity.Property(x => x.FirstName).HasMaxLength(100);
            entity.Property(x => x.LastName).HasMaxLength(100);
            entity.Property(x => x.PhoneNumber).HasMaxLength(50);
            entity.Property(x => x.Bio).HasMaxLength(300);
            entity.Property(x => x.ProfileImageUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<Listing>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(160);
            entity.Property(x => x.Description).HasMaxLength(3000);
            entity.Property(x => x.PropertyType).HasMaxLength(80);
            entity.Property(x => x.Country).HasMaxLength(100);
            entity.Property(x => x.City).HasMaxLength(100);
            entity.Property(x => x.AddressLine).HasMaxLength(300);
            entity.Property(x => x.Latitude).HasPrecision(9, 6);
            entity.Property(x => x.Longitude).HasPrecision(9, 6);
            entity.Property(x => x.PricePerNight).HasPrecision(18, 2);
            entity.Property(x => x.CleaningFee).HasPrecision(18, 2);
            entity.Property(x => x.ServiceFee).HasPrecision(18, 2);

            entity.HasIndex(x => new { x.Country, x.City });
            entity.HasIndex(x => x.PricePerNight);
            entity.HasIndex(x => x.Status);

            entity.HasOne(x => x.Host)
                .WithMany(x => x.ListingsHosted)
                .HasForeignKey(x => x.HostId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Amenity>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(100);
            entity.Property(x => x.Category).HasMaxLength(100);
        });

        modelBuilder.Entity<ListingAmenity>(entity =>
        {
            entity.HasKey(x => new { x.ListingId, x.AmenityId });

            entity.HasOne(x => x.Listing)
                .WithMany(x => x.ListingAmenities)
                .HasForeignKey(x => x.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Amenity)
                .WithMany(x => x.ListingAmenities)
                .HasForeignKey(x => x.AmenityId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ListingPhoto>(entity =>
        {
            entity.Property(x => x.Url).HasMaxLength(1000);

            entity.HasOne(x => x.Listing)
                .WithMany(x => x.Photos)
                .HasForeignKey(x => x.ListingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AvailabilityBlock>(entity =>
        {
            entity.Property(x => x.Reason).HasMaxLength(200);

            entity.HasOne(x => x.Listing)
                .WithMany(x => x.AvailabilityBlocks)
                .HasForeignKey(x => x.ListingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.Property(x => x.NightlyRate).HasPrecision(18, 2);
            entity.Property(x => x.CleaningFee).HasPrecision(18, 2);
            entity.Property(x => x.ServiceFee).HasPrecision(18, 2);
            entity.Property(x => x.TotalPrice).HasPrecision(18, 2);
            entity.Property(x => x.SpecialRequests).HasMaxLength(1000);

            entity.HasIndex(x => x.ListingId);
            entity.HasIndex(x => x.GuestId);
            entity.HasIndex(x => new { x.ListingId, x.CheckInDate, x.CheckOutDate });

            entity.HasOne(x => x.Listing)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Guest)
                .WithMany(x => x.BookingsAsGuest)
                .HasForeignKey(x => x.GuestId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.Currency).HasMaxLength(10);
            entity.Property(x => x.Provider).HasMaxLength(100);
            entity.Property(x => x.TransactionReference).HasMaxLength(200);

            entity.HasIndex(x => x.BookingId).IsUnique();

            entity.HasOne(x => x.Booking)
                .WithOne(x => x.Payment)
                .HasForeignKey<Payment>(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(120);
            entity.Property(x => x.Comment).HasMaxLength(2000);

            entity.HasIndex(x => x.ListingId);
            entity.HasIndex(x => x.AuthorId);
            entity.HasIndex(x => x.BookingId).IsUnique();

            entity.HasOne(x => x.Listing)
                .WithMany(x => x.Reviews)
                .HasForeignKey(x => x.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Booking)
                .WithOne(x => x.Review)
                .HasForeignKey<Review>(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Author)
                .WithMany(x => x.ReviewsWritten)
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WishlistItem>(entity =>
        {
            entity.HasIndex(x => new { x.UserId, x.ListingId }).IsUnique();

            entity.HasOne(x => x.User)
                .WithMany(x => x.WishlistItems)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Listing)
                .WithMany(x => x.WishlistItems)
                .HasForeignKey(x => x.ListingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.Property(x => x.Body).HasMaxLength(2000);
            entity.HasIndex(x => x.BookingId);
            entity.HasIndex(x => x.SenderId);
            entity.HasIndex(x => x.ReceiverId);

            entity.HasOne(x => x.Booking)
                .WithMany(x => x.Messages)
                .HasForeignKey(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Sender)
                .WithMany(x => x.MessagesSent)
                .HasForeignKey(x => x.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Receiver)
                .WithMany(x => x.MessagesReceived)
                .HasForeignKey(x => x.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
