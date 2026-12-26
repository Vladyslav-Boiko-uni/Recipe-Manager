using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Models;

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

// Ziskanie vsetkych receptov z databazy
app.MapGet("/api/recipes", async (RecipeDbContext dbContext) =>
{
    var recipes = await dbContext.Recipes.ToListAsync();

    return Results.Ok(recipes);
});

// Ziskanie vsetkych kategorii z databazy
app.MapGet("/api/categories", async (RecipeDbContext dbContext) =>
{
    var categories = await dbContext.Categories.ToListAsync();
    return Results.Ok(categories);
});

// Ziskanie kategorie podla ID
app.MapGet("/api/categories/{id:int}", async (
    int id,
    RecipeDbContext dbContext) =>
{
    var category = await dbContext.Categories.FindAsync(id);

    if (category == null)
    {
        return Results.NotFound("Kategoria neexistuje.");
    }

    return Results.Ok(category);
});

// Vytvorenie novej kategorie
app.MapPost("/api/categories", async (
    Category category,
    RecipeDbContext dbContext) =>
{
    if (string.IsNullOrWhiteSpace(category.Name))
    {
        return Results.BadRequest("Nazov kategorie je povinny.");
    }

    dbContext.Categories.Add(category);

    await dbContext.SaveChangesAsync();

    return Results.Created($"/api/categories/{category.Id}", category);
});

app.Run();