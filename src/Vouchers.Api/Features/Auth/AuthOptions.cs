namespace Vouchers.Api.Features.Auth;

public sealed class AuthOptions
{
    public const string Section = "Auth";
    public const int MinPasswordLength = 10;
    public const int MaxPasswordLength = 128;

    public int TokenLifetimeHours { get; set; } = 12;

    /// <summary>Password attempts allowed per client address per minute.</summary>
    public int LoginPermitLimit { get; set; } = 5;
}
