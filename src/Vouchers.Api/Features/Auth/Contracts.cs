using System.ComponentModel.DataAnnotations;

namespace Vouchers.Api.Features.Auth;

public sealed record LoginRequest(
    [Required, StringLength(64)] string Username,
    [Required, StringLength(AuthOptions.MaxPasswordLength)] string Password);

public sealed record LoginResponse(string Token, DateTimeOffset ExpiresAt);

public sealed record ChangePasswordRequest(
    [Required, StringLength(AuthOptions.MaxPasswordLength)] string CurrentPassword,
    [Required, StringLength(AuthOptions.MaxPasswordLength, MinimumLength = AuthOptions.MinPasswordLength)] string NewPassword);
