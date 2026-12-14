using System.Text.Json;
using System.Text.Json.Serialization;
using NetVue.Application.Books;

namespace NetVue.Application.Books;

public static class SampleBooks
{
    public static IReadOnlyList<Book> GetAll() =>
    [
        new Book
        {
            Id = 1,
            Title = "El principito",
            Author = "Antoine de Saint-Exupéry",
            Status = BookStatus.Read
        },
        new Book
        {
            Id = 2,
            Title = "Ficciones",
            Author = "Jorge Luis Borges",
            Status = BookStatus.Reading
        },
        new Book
        {
            Id = 3,
            Title = "La tregua",
            Author = "Mario Benedetti",
            Status = BookStatus.Pending
        }
    ];
}