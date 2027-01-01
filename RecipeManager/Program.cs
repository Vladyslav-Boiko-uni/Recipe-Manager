using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Interfaces;
using RecipeManager.Services;
using RecipeManager.Exporters;
using RecipeManager.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RecipeDbContext>(options =>
    options.UseSqlite("Data Source=RecipeManager.db"));

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IIngredientService, IngredientService>();

builder.Services.AddScoped<RecipeCreatedHandler>();

builder.Services.AddScoped<IRecipeService>(provider =>
{
    var dbContext = provider.GetRequiredService<RecipeDbContext>();
    var logger = provider.GetRequiredService<ILogger<RecipeService>>();
    var handler = provider.GetRequiredService<RecipeCreatedHandler>();

    var service = new RecipeService(dbContext, logger);

    service.RecipeCreated += handler.Handle;

    return service;
});

builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddScoped<IRecipeExporter, JsonRecipeExporter>();
builder.Services.AddScoped<IRecipeExporter, CsvRecipeExporter>();
builder.Services.AddScoped<IRecipeExportService, RecipeExportService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();