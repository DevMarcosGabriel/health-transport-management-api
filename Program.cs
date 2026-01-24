using health_transport_management.api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Swagger
// Endpoints

var app = builder.Build();

app.MapGet("/", () => "Health Transport Management API");

app.Run();
