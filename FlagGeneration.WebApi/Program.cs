using FlagGeneration;      // from your Core project
using Svg;
using System.Text;

// CORS so your static site can call this
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(o =>
{
    o.AddPolicy("site", p => p
        .WithOrigins("https://psvacha.net", "http://localhost:7073")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("site");

// GET /flag?seed=123
app.MapGet("/flag", (int seed) =>
{
    // Generate the SVG
    var svg = FlagGenerator.GenerateFlag(seed, debug: false);

    // Fixed size
    svg.Width = 1200;
    svg.Height = 800;

    // Write SVG to memory
    using var ms = new MemoryStream();
    svg.Write(ms);
    var bytes = ms.ToArray();

    // Return as file response
    return Results.File(bytes, "image/svg+xml; charset=utf-8", $"flag_{seed}.svg");
});

app.MapGet("/health", () => "ok");

app.Run();
