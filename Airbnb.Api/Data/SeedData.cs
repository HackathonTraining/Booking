using Airbnb.Api.Models.Entities;
using Airbnb.Api.Models.Enums;
using Airbnb.Api.Services.Auth;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Data;

public static class SeedData
{
    private const int TargetListingCount = 50;
    private const int MinimumHostCount = 10;

    private static readonly string[] PropertyTypes =
    [
        "Apartment",
        "Loft",
        "Studio",
        "Condo",
        "Villa",
        "Cabin",
        "Townhouse",
        "Guesthouse"
    ];

    private static readonly string[] TitleAdjectives =
    [
        "Cozy",
        "Modern",
        "Bright",
        "Elegant",
        "Urban",
        "Scenic",
        "Stylish",
        "Quiet",
        "Luxury",
        "Charming",
        "Central",
        "Panoramic"
    ];

    private static readonly string[] StreetNames =
    [
        "Maple",
        "Ocean",
        "Sunset",
        "Harbor",
        "Liberty",
        "Garden",
        "Cedar",
        "Riverside",
        "Aurora",
        "Oak",
        "Park",
        "Bay"
    ];

    private static readonly string[] PhotoUrls =
    [
        "https://images.unsplash.com/photo-1505691938895-1758d7feb511?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1493809842364-78817add7ffb?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1484154218962-a197022b5858?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1493663284031-b7e3aefcae8e?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1523217582562-09d0def993a6?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1501183638710-841dd1904471?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1505692952047-1a78307da8c7?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1513694203232-719a280e022f?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1464890100898-a385f744067f?auto=format&fit=crop&w=1200&q=80",
        "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=1200&q=80"
    ];

    private static readonly HostSeed[] HostSeeds =
    [
        new("Alex", "Host", "Superhost in Baku"),
        new("Nadia", "Karim", "Local host who loves helping travelers discover neighborhoods."),
        new("Murad", "Aliyev", "Tech professional hosting smart and cozy homes."),
        new("Lina", "Santos", "Design-focused host with bright, stylish apartments."),
        new("Kenan", "Brown", "Hospitality enthusiast offering smooth self check-in stays."),
        new("Farah", "Miller", "Family-friendly host with practical, spacious properties."),
        new("Omar", "Chen", "Business-travel host with fast WiFi and workspaces."),
        new("Sara", "Lopez", "Weekend-getaway expert with scenic homes."),
        new("Elvin", "Walker", "City-center host with local recommendations."),
        new("Aysel", "Garcia", "Boutique stay curator with premium service."),
        new("David", "Ibrahim", "Host focused on comfort, cleanliness, and quick support."),
        new("Leyla", "Reed", "Warm host offering modern apartments for all trip types.")
    ];

    private static readonly LocationSeed[] LocationSeeds =
    [
        new("Azerbaijan", "Baku", 40.409264m, 49.867092m),
        new("Turkey", "Istanbul", 41.008198m, 28.978359m),
        new("Georgia", "Tbilisi", 41.715137m, 44.827095m),
        new("United Arab Emirates", "Dubai", 25.204849m, 55.270782m),
        new("Italy", "Rome", 41.902782m, 12.496366m),
        new("France", "Paris", 48.856613m, 2.352222m),
        new("Spain", "Barcelona", 41.385063m, 2.173404m),
        new("Portugal", "Lisbon", 38.722252m, -9.139337m),
        new("United Kingdom", "London", 51.507351m, -0.127758m),
        new("Germany", "Berlin", 52.520008m, 13.404954m),
        new("United States", "New York", 40.712776m, -74.005974m),
        new("Japan", "Tokyo", 35.676191m, 139.650311m)
    ];

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordService = scope.ServiceProvider.GetRequiredService<IPasswordService>();

        await EnsureSchemaAsync(db);
        await EnsureAmenitiesAsync(db);
        await EnsureCoreAccountsAsync(db, passwordService);

        var hosts = await EnsureHostPoolAsync(db, passwordService);
        await EnsureListingsAsync(db, hosts);
    }

    private static async Task EnsureAmenitiesAsync(AppDbContext db)
    {
        if (await db.Amenities.AnyAsync())
        {
            return;
        }

        var amenities = new List<Amenity>
        {
            new() { Name = "WiFi", Category = "Essentials", IsCore = true },
            new() { Name = "Air Conditioning", Category = "Essentials", IsCore = true },
            new() { Name = "Heating", Category = "Essentials", IsCore = true },
            new() { Name = "Kitchen", Category = "Essentials", IsCore = true },
            new() { Name = "Washer", Category = "Essentials", IsCore = false },
            new() { Name = "Dryer", Category = "Essentials", IsCore = false },
            new() { Name = "Free Parking", Category = "Location", IsCore = false },
            new() { Name = "Pool", Category = "Leisure", IsCore = false },
            new() { Name = "Hot Tub", Category = "Leisure", IsCore = false },
            new() { Name = "Gym", Category = "Leisure", IsCore = false },
            new() { Name = "Dedicated Workspace", Category = "Business", IsCore = false },
            new() { Name = "Pet Friendly", Category = "Policies", IsCore = false },
            new() { Name = "Self Check-In", Category = "Safety", IsCore = false },
            new() { Name = "Smoke Alarm", Category = "Safety", IsCore = true }
        };

        await db.Amenities.AddRangeAsync(amenities);
        await db.SaveChangesAsync();
    }

    private static async Task EnsureCoreAccountsAsync(AppDbContext db, IPasswordService passwordService)
    {
        await EnsureUserAsync(
            db,
            passwordService,
            email: "admin@airbnb.local",
            password: "Admin123!",
            firstName: "Platform",
            lastName: "Admin",
            role: UserRole.Admin,
            bio: "Default admin account");

        await EnsureUserAsync(
            db,
            passwordService,
            email: "host@airbnb.local",
            password: "Host123!",
            firstName: "Alex",
            lastName: "Host",
            role: UserRole.Host,
            bio: "Superhost in Baku");

        await EnsureUserAsync(
            db,
            passwordService,
            email: "guest@airbnb.local",
            password: "Guest123!",
            firstName: "Jamie",
            lastName: "Guest",
            role: UserRole.Guest,
            bio: "Loves city apartments");

        await db.SaveChangesAsync();
    }

    private static async Task<List<User>> EnsureHostPoolAsync(AppDbContext db, IPasswordService passwordService)
    {
        var hosts = await db.Users
            .Where(x => x.Role == UserRole.Host && x.IsActive)
            .OrderBy(x => x.CreatedAtUtc)
            .ToListAsync();

        if (hosts.Count >= MinimumHostCount)
        {
            return hosts;
        }

        var seedIndex = 1;
        var emailIndex = 2;

        while (hosts.Count < MinimumHostCount)
        {
            var email = $"host{emailIndex}@airbnb.local";
            emailIndex += 1;

            var existing = await db.Users.FirstOrDefaultAsync(x => x.Email == email);
            if (existing is not null)
            {
                if (existing.Role == UserRole.Host && existing.IsActive)
                {
                    hosts.Add(existing);
                }

                continue;
            }

            var profile = HostSeeds[seedIndex % HostSeeds.Length];
            seedIndex += 1;

            var (hash, salt) = passwordService.HashPassword("Host123!");

            var host = new User
            {
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                Bio = profile.Bio,
                Role = UserRole.Host,
                IsActive = true
            };

            db.Users.Add(host);
            hosts.Add(host);
        }

        await db.SaveChangesAsync();

        return hosts;
    }

    private static async Task EnsureListingsAsync(AppDbContext db, IReadOnlyList<User> hosts)
    {
        var existingCount = await db.Listings.CountAsync();
        if (existingCount >= TargetListingCount || hosts.Count == 0)
        {
            return;
        }

        var amenities = await db.Amenities
            .AsNoTracking()
            .ToListAsync();

        if (amenities.Count == 0)
        {
            return;
        }

        var random = new Random(20260419 + existingCount);
        var neededCount = TargetListingCount - existingCount;
        var listings = new List<Listing>(neededCount);

        for (var index = 0; index < neededCount; index += 1)
        {
            var sequence = existingCount + index;
            var location = LocationSeeds[sequence % LocationSeeds.Length];
            var host = hosts[sequence % hosts.Count];
            var propertyType = PropertyTypes[random.Next(PropertyTypes.Length)];
            var adjective = TitleAdjectives[sequence % TitleAdjectives.Length];

            var bedrooms = random.Next(1, 4);
            var beds = Math.Max(bedrooms, random.Next(bedrooms, bedrooms + 3));
            var maxGuests = Math.Clamp(beds + random.Next(1, 3), 2, 8);

            var bathrooms = random.Next(0, 3) switch
            {
                0 => 1.0m,
                1 => 1.5m,
                _ => 2.0m
            };

            var basePrice = random.Next(55, 380);
            var cleaningFee = random.Next(12, 75);
            var serviceFee = random.Next(10, 45);

            var latitudeOffset = (decimal)(random.NextDouble() * 0.08 - 0.04);
            var longitudeOffset = (decimal)(random.NextDouble() * 0.08 - 0.04);

            var listing = new Listing
            {
                HostId = host.Id,
                Title = $"{adjective} {propertyType} in {location.City}",
                Description = $"Comfortable {propertyType.ToLowerInvariant()} in {location.City} with fast WiFi, thoughtful amenities, and easy access to top local spots.",
                PropertyType = propertyType,
                Country = location.Country,
                City = location.City,
                AddressLine = $"{100 + (sequence % 900)} {StreetNames[sequence % StreetNames.Length]} Street",
                Latitude = decimal.Round(location.Latitude + latitudeOffset, 6),
                Longitude = decimal.Round(location.Longitude + longitudeOffset, 6),
                MaxGuests = maxGuests,
                Bedrooms = bedrooms,
                Beds = beds,
                Bathrooms = bathrooms,
                PricePerNight = basePrice,
                CleaningFee = cleaningFee,
                ServiceFee = serviceFee,
                InstantBook = random.Next(0, 100) < 65,
                Status = ListingStatus.Published
            };

            var amenitySelection = amenities
                .OrderBy(_ => random.Next())
                .Take(random.Next(5, 9))
                .Select(x => x.Id)
                .Distinct()
                .ToList();

            foreach (var amenityId in amenitySelection)
            {
                listing.ListingAmenities.Add(new ListingAmenity
                {
                    ListingId = listing.Id,
                    AmenityId = amenityId
                });
            }

            for (var photoIndex = 0; photoIndex < 3; photoIndex += 1)
            {
                var photoUrl = PhotoUrls[(sequence + photoIndex) % PhotoUrls.Length];
                listing.Photos.Add(new ListingPhoto
                {
                    ListingId = listing.Id,
                    Url = photoUrl,
                    IsPrimary = photoIndex == 0,
                    DisplayOrder = photoIndex
                });
            }

            listings.Add(listing);
        }

        await db.Listings.AddRangeAsync(listings);
        await db.SaveChangesAsync();
    }

    private static async Task<User?> EnsureUserAsync(
        AppDbContext db,
        IPasswordService passwordService,
        string email,
        string password,
        string firstName,
        string lastName,
        UserRole role,
        string bio)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var existing = await db.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail);
        if (existing is not null)
        {
            return existing;
        }

        var (hash, salt) = passwordService.HashPassword(password);

        var user = new User
        {
            Email = normalizedEmail,
            PasswordHash = hash,
            PasswordSalt = salt,
            FirstName = firstName,
            LastName = lastName,
            Role = role,
            IsActive = true,
            Bio = bio
        };

        db.Users.Add(user);
        return user;
    }

    private static async Task EnsureSchemaAsync(AppDbContext db)
    {
        await using var connection = db.Database.GetDbConnection();
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Amenities';";
        var amenitiesTableCount = Convert.ToInt32(await command.ExecuteScalarAsync());

        await connection.CloseAsync();

        if (amenitiesTableCount > 0)
        {
            return;
        }

        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
    }

    private sealed record HostSeed(string FirstName, string LastName, string Bio);

    private sealed record LocationSeed(string Country, string City, decimal Latitude, decimal Longitude);
}
