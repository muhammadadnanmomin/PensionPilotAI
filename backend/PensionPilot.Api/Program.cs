using PensionPilot.Application.Retirement;
using PensionPilot.Domain.Retirement;

var builder = WebApplication.CreateBuilder(args);

// Register retirement projection dependencies.
builder.Services.AddSingleton<RetirementProjectionCalculator>();

builder.Services.AddScoped<
    IRetirementProjectionService,
    RetirementProjectionService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }