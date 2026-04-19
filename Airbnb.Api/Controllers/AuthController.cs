using Airbnb.Api.Data;
using Airbnb.Api.DTOs.Auth;
using Airbnb.Api.Mapping;
using Airbnb.Api.Models.Entities;
using Airbnb.Api.Models.Enums;
using Airbnb.Api.Services.Auth;
using Airbnb.Api.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Api.Controllers;

[Route("api/auth")]
public class AuthController(
    AppDbContext db,
    IPasswordService passwordService,
    IJwtTokenService jwtTokenService,
    IUserContext userContext) : BaseApiController
{
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        if (request.Role == UserRole.Admin)
        {
            return BadRequest(new { error = "Admin role cannot be self-assigned." });
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var exists = await db.Users.AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (exists)
        {
            return Conflict(new { error = "Email is already registered." });
        }

        var (hash, salt) = passwordService.HashPassword(request.Password);

        var user = new User
        {
            Email = normalizedEmail,
            PasswordHash = hash,
            PasswordSalt = salt,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            Bio = request.Bio?.Trim(),
            Role = request.Role,
            IsActive = true
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        var token = jwtTokenService.GenerateToken(user);
        var response = new AuthResponse
        {
            Token = token.Token,
            ExpiresAtUtc = token.ExpiresAtUtc,
            User = user.ToUserProfileResponse()
        };

        return CreatedAtAction(nameof(Me), routeValues: null, value: response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            return Unauthorized(new { error = "Invalid credentials." });
        }

        if (!user.IsActive)
        {
            return Forbid();
        }

        var verified = passwordService.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt);
        if (!verified)
        {
            return Unauthorized(new { error = "Invalid credentials." });
        }

        var token = jwtTokenService.GenerateToken(user);
        var response = new AuthResponse
        {
            Token = token.Token,
            ExpiresAtUtc = token.ExpiresAtUtc,
            User = user.ToUserProfileResponse()
        };

        return Ok(response);
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(Airbnb.Api.DTOs.Users.UserProfileResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(userContext, out var userId))
        {
            return Unauthorized();
        }

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(user.ToUserProfileResponse());
    }
}
