using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
public class LibraryDb(DbContextOptions<LibraryDb> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Copy> Copies => Set<Copy>();
}
public class Author
{
    public int Id { get; set; }
    [JsonPropertyName("first_name")] public string Name { get; set; } = "";
    [JsonPropertyName("last_name")] public string Surname { get; set; } = "";
}
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    [JsonIgnore] public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
public class Copy
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
}
public record AuthorInput([property: JsonPropertyName("first_name")] string? Name, [property: JsonPropertyName("last_name")] string? Surname);
public record BookInput(string? Title, int Year, int AuthorId);
public record CopyInput(int BookId);

