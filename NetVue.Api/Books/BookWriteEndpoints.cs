using NetVue.Application.Books;
using NetVue.Data;

namespace NetVue.Api.Books;

internal static class BookWriteEndpoints
{
    public static void MapBookWriteEndpoints(this WebApplication app)
    {
        var books = app.MapGroup("/api/books");

        books.MapPost("", CreateAsync);
        books.MapPut("/{id:int}", UpdateAsync);
        books.MapPatch("/{id:int}/status", ChangeStatusAsync);
        books.MapDelete("/{id:int}", DeleteAsync);
    }

    private static async Task<IResult> CreateAsync(
        BookDetailsRequest request, BookCatalogDbContext db, CancellationToken ct)
    {
        var title = request.Title?.Trim();
        var author = request.Author?.Trim();

        if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author))
            return Results.BadRequest(new { message = "El título y el autor son obligatorios." });

        var book = new Book { Title = title, Author = author, Status = BookStatus.Pending };
        db.Books.Add(book);
        await db.SaveChangesAsync(ct);

        return Results.Json(book, statusCode: StatusCodes.Status201Created);
    }

    private static async Task<IResult> UpdateAsync(
        int id, BookDetailsRequest request, BookCatalogDbContext db, CancellationToken ct)
    {
        var title = request.Title?.Trim();
        var author = request.Author?.Trim();

        if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author))
            return Results.BadRequest(new { message = "El título y el autor son obligatorios." });

        var book = await db.Books.FindAsync([id], ct);
        if (book is null)
            return Results.NotFound();

        book.Title = title;
        book.Author = author;
        await db.SaveChangesAsync(ct);

        return Results.Ok(book);
    }

    private static async Task<IResult> ChangeStatusAsync(
        int id, ChangeBookStatusRequest request, BookCatalogDbContext db, CancellationToken ct)
    {
        if (request.Status is not BookStatus status || !Enum.IsDefined(status))
            return Results.BadRequest(new { message = "El estado de lectura no es válido." });

        var book = await db.Books.FindAsync([id], ct);
        if (book is null)
            return Results.NotFound();

        if (book.Status == status)
            return Results.Ok(book);

        var canAdvance = (book.Status, status) is
            (BookStatus.Pending, BookStatus.Reading) or
            (BookStatus.Reading, BookStatus.Read);

        if (!canAdvance)
            return Results.Conflict(new { message = "El cambio de estado no está permitido." });

        book.Status = status;
        await db.SaveChangesAsync(ct);

        return Results.Ok(book);
    }

    private static async Task<IResult> DeleteAsync(
        int id, BookCatalogDbContext db, CancellationToken ct)
    {
        var book = await db.Books.FindAsync([id], ct);
        if (book is null)
            return Results.NotFound();

        db.Books.Remove(book);
        await db.SaveChangesAsync(ct);

        return Results.NoContent();
    }
}

internal sealed record BookDetailsRequest(string? Title, string? Author);
internal sealed record ChangeBookStatusRequest(BookStatus? Status);