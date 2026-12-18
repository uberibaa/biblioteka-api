using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<LibraryDb>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Library") ?? "Data Source=library.db"));
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins("http://localhost:5500", "http://127.0.0.1:5500").AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<LibraryDb>().Database.MigrateAsync();

var authors = app.MapGroup("/authors");
authors.MapGet("/", async (LibraryDb db) =>
    await db.Authors.OrderBy(x => x.Id).AsNoTracking().ToListAsync());
authors.MapGet("/{id:int}", async Task<IResult> (int id, LibraryDb db) =>
{
    var entity = await db.Authors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    return entity is null ? Results.NotFound() : Results.Ok(entity);
});
authors.MapPost("/", (AuthorInput input, LibraryDb db) => SaveAuthor(null, input, db));
authors.MapPut("/{id:int}", (int id, AuthorInput input, LibraryDb db) => SaveAuthor(id, input, db));
authors.MapDelete("/{id:int}", async Task<IResult> (int id, LibraryDb db) =>
{
    var entity = await db.Authors.FindAsync(id);
    if (entity is null) return Results.NotFound();
    db.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

static async Task<IResult> SaveAuthor(int? id, AuthorInput input, LibraryDb db)
{
    var entity = id is int value ? await db.Authors.FindAsync(value) : new Author();
    if (entity is null) return Results.NotFound();
    if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Surname))
            return Results.BadRequest(new { error = "Podaj imię i nazwisko." });
    entity.Name = input.Name.Trim(); entity.Surname = input.Surname.Trim();
    if (id is null) db.Authors.Add(entity);
    await db.SaveChangesAsync();
    return id is null ? Results.Created($"/authors/{entity.Id}", entity) : Results.NoContent();
}

var books = app.MapGroup("/books");
books.MapGet("/", async (int? authorId, LibraryDb db) =>
    await db.Books.Include(x => x.Author).Where(x => !authorId.HasValue || x.AuthorId == authorId.Value).OrderBy(x => x.Id).AsNoTracking().ToListAsync());
books.MapGet("/{id:int}", async Task<IResult> (int id, LibraryDb db) =>
{
    var entity = await db.Books.Include(x => x.Author).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    return entity is null ? Results.NotFound() : Results.Ok(entity);
});
books.MapPost("/", (BookInput input, LibraryDb db) => SaveBook(null, input, db));
books.MapPut("/{id:int}", (int id, BookInput input, LibraryDb db) => SaveBook(id, input, db));
books.MapDelete("/{id:int}", async Task<IResult> (int id, LibraryDb db) =>
{
    var entity = await db.Books.FindAsync(id);
    if (entity is null) return Results.NotFound();
    db.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

static async Task<IResult> SaveBook(int? id, BookInput input, LibraryDb db)
{
    var entity = id is int value ? await db.Books.FindAsync(value) : new Book();
    if (entity is null) return Results.NotFound();
    if (string.IsNullOrWhiteSpace(input.Title) || input.Year < 0)
            return Results.BadRequest(new { error = "Podaj tytuł i prawidłowy rok publikacji." });
        var parent = await db.Authors.FindAsync(input.AuthorId);
        if (parent is null) return Results.BadRequest(new { error = "Autor nie istnieje." });
    entity.Title = input.Title.Trim(); entity.Year = input.Year; entity.AuthorId = parent.Id; entity.Author = parent;
    if (id is null) db.Books.Add(entity);
    await db.SaveChangesAsync();
    return id is null ? Results.Created($"/books/{entity.Id}", entity) : Results.NoContent();
}

var copies = app.MapGroup("/copies");
copies.MapGet("/", async (int? bookId, LibraryDb db) =>
    await db.Copies.Include(x => x.Book).ThenInclude(x => x.Author).Where(x => !bookId.HasValue || x.BookId == bookId.Value).OrderBy(x => x.Id).AsNoTracking().ToListAsync());
copies.MapGet("/{id:int}", async Task<IResult> (int id, LibraryDb db) =>
{
    var entity = await db.Copies.Include(x => x.Book).ThenInclude(x => x.Author).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    return entity is null ? Results.NotFound() : Results.Ok(entity);
});
copies.MapPost("/", (CopyInput input, LibraryDb db) => SaveCopy(null, input, db));
copies.MapPut("/{id:int}", (int id, CopyInput input, LibraryDb db) => SaveCopy(id, input, db));
copies.MapDelete("/{id:int}", async Task<IResult> (int id, LibraryDb db) =>
{
    var entity = await db.Copies.FindAsync(id);
    if (entity is null) return Results.NotFound();
    db.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

static async Task<IResult> SaveCopy(int? id, CopyInput input, LibraryDb db)
{
    var entity = id is int value ? await db.Copies.FindAsync(value) : new Copy();
    if (entity is null) return Results.NotFound();
    var parent = await db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == input.BookId);
        if (parent is null) return Results.BadRequest(new { error = "Książka nie istnieje." });
    entity.BookId = parent.Id; entity.Book = parent;
    if (id is null) db.Copies.Add(entity);
    await db.SaveChangesAsync();
    return id is null ? Results.Created($"/copies/{entity.Id}", entity) : Results.NoContent();
}

app.Run();

