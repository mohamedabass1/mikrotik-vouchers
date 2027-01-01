using System.Security.Claims;
using Vouchers.Api.Errors;

namespace Vouchers.Api.Features.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder api)
    {
        var group = api.MapGroup("/auth").WithTags("Auth");

        group.MapPost("/login", async (LoginRequest request, AuthService auth, CancellationToken ct) =>
                await auth.LoginAsync(request.Username, request.Password, ct) is { } response
                    ? Results.Ok(response)
                    : ApiErrors.Problem(401, "auth.invalid_credentials", "Wrong username or password."))
            .AllowAnonymous()
            .RequireRateLimiting(AuthServices.PasswordPolicy)
            .WithSummary("Get a bearer token")
            .Produces<LoginResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(401)
            .ProducesProblem(429);

        group.MapPost("/logout", async (ClaimsPrincipal user, AuthService auth, CancellationToken ct) =>
            {
                await auth.RevokeAsync(long.Parse(user.FindFirstValue(TokenAuthenticationHandler.TokenIdClaim)!), ct);
                return Results.NoContent();
            })
            .WithSummary("Revoke the current token")
            .Produces(204)
            .ProducesProblem(401);

        group.MapPost("/password", async (ChangePasswordRequest request, ClaimsPrincipal user, AuthService auth, CancellationToken ct) =>
            {
                var adminId = long.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
                return await auth.ChangePasswordAsync(adminId, request.CurrentPassword, request.NewPassword, ct)
                    ? Results.NoContent()
                    : ApiErrors.Problem(400, "auth.wrong_password", "The current password is wrong.");
            })
            .RequireRateLimiting(AuthServices.PasswordPolicy)
            .WithSummary("Change the password and revoke every token")
            .Produces(204)
            .ProducesValidationProblem()
            .ProducesProblem(401)
            .ProducesProblem(429);
    }
}
