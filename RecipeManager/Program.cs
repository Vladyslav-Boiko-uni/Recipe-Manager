using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;

var builder = WebApplication.CreateBuilder(args);

// Registracia sluzieb pre databazu
builder.Services.AddDbContext<RecipeDbContext>(options =>
    options.UseSqlite("Data Source=RecipeManager.db"));

// Registracia sluzieb pre Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Nastavenie Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Testovaci endpoint
app.MapGet("/api/status", () =>
{
    return Results.Ok(new
    {
        Message = "RecipeManager API is running!",
        Status = "OK"
    });
});

app.Run();