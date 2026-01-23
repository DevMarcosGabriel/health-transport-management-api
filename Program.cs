var builder = WebApplication.CreateBuilder(args);

// Aqui depois entram:
// DbContext
// Swagger
// Endpoints

var app = builder.Build();

app.MapGet("/", () => "Health Transport Management API");

app.Run();
