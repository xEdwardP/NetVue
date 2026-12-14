using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetVue.Data.Migrations;

/// <inheritdoc />
public partial class _20261214050938_SeedSampleBooks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Books",
            columns: new[] { "Id", "Title", "Author", "Status" },
            values: new object[,]
            {
            { 1, "El principito", "Antoine de Saint-Exupéry", 2 },
            { 2, "Ficciones", "Jorge Luis Borges", 1 },
            { 3, "La tregua", "Mario Benedetti", 0 }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var bookId in new[] { 1, 2, 3 })
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: bookId);
        }
    }
}