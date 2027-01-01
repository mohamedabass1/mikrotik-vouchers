using Vouchers.Api.Errors;
using Vouchers.Api.Features.Health;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiErrors();
builder.Services.AddValidation();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.MapHealthEndpoints();

app.Run();
