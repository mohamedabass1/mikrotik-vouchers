using Vouchers.Api.Data;
using Vouchers.Api.Errors;
using Vouchers.Api.Features.Auth;
using Vouchers.Api.Features.Health;
using Vouchers.Api.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiErrors();
builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddVouchersData();
builder.Services.AddSecretProtection();
builder.Services.AddVouchersAuth();

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

if (AdminCommand.Matches(args))
    return await AdminCommand.RunAsync(app.Services, args, Console.Out, AdminCommand.ReadHidden);

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapOpenApi();
app.MapHealthEndpoints();

var api = app.MapGroup("/api/v1");
api.MapAuthEndpoints();

app.Run();
return 0;
