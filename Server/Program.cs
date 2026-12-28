using Client;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOutputCache();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);
var app = builder.Build();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseOutputCache();

var audio = new Category(1, "Audio");
var desk = new Category(2, "Workspace");
var tech = new Category(3, "Accessories");
Product[] catalog = [
    new(101, "Studio headphones", 129.00m, 14, audio),
    new(102, "Compact keyboard", 79.50m, 4, desk),
    new(103, "USB-C hub", 54.00m, 22, tech),
    new(104, "Monitor stand", 85.00m, 0, desk),
    new(105, "Wireless mouse", 39.00m, 31, tech),
    new(106, "Desktop speakers", 115.00m, 3, audio),
    new(107, "Laptop riser", 64.00m, 16, desk),
    new(108, "Braided USB-C cable", 12.50m, 48, tech)
];

app.MapGet("/api/productlist", () => Results.Ok(catalog))
    .CacheOutput(policy => policy.Expire(TimeSpan.FromSeconds(30)));
app.MapGet("/api/products", () => Results.Ok(catalog))
    .CacheOutput(policy => policy.Expire(TimeSpan.FromSeconds(30)));
app.MapGet("/api/products/{id:int}", (int id) =>
    catalog.FirstOrDefault(p => p.Id == id) is Product item
        ? Results.Ok(item) : Results.NotFound(new { error = "Product not found" }));
app.MapFallbackToFile("index.html");
app.Run();
