var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Безопасность
app.UseHttpsRedirection();

// Статические файлы из wwwroot (собранный React)
app.UseDefaultFiles(); // index.html как страница по умолчанию
app.UseStaticFiles();

app.MapGet("/api/weather", () =>
{
    var summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild" };
    return Enumerable.Range(1, 5)
        .Select(index => new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
});

// ============ SPA FALLBACK ============
// Все не-API запросы → index.html (для React Router)
app.MapFallbackToFile("index.html");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}