namespace NetVue.Application.Books;

public enum BookStatus
{
    Pending,
    Reading,
    Read
}

public sealed class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public BookStatus Status { get; set; } = BookStatus.Pending;
}