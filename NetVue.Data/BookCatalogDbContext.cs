using Microsoft.EntityFrameworkCore;
using NetVue.Application.Books;

namespace NetVue.Data;

public sealed class BookCatalogDbContext : DbContext
{
    public BookCatalogDbContext(DbContextOptions<BookCatalogDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
}