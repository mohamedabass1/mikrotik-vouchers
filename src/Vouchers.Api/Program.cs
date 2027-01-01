using Vouchers.Api.Data;
using Vouchers.Api.Errors;
using Vouchers.Api.Features.Health;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiErrors();
builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddVouchersData();

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.MapHealthEndpoints();

app.Run();
