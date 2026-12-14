using Microsoft.EntityFrameworkCore;
using NetVue.Api.Books;
using NetVue.Application.Books;
using NetVue.Data;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("BookCatalog") ?? throw new InvalidOperationException("The BookCatalog connection string is missing.");

builder.Services.AddDbContext<BookCatalogDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter<BookStatus>(JsonNamingPolicy.CamelCase));
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/books", async (BookCatalogDbContext db, CancellationToken cancellationToken) =>
{
    var books = await db.Books.AsNoTracking().OrderBy(book => book.Id).ToListAsync(cancellationToken);

    return Results.Ok(books);
});
app.MapBookWriteEndpoints();

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}