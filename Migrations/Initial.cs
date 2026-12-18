using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

[DbContext(typeof(LibraryDb))]
[Migration("20261218080000_Initial")]
public class Initial : Migration
{
    protected override void Up(MigrationBuilder m)
    {
        m.Sql("""
            CREATE TABLE Authors (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Surname TEXT NOT NULL);
            CREATE TABLE Books (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT NOT NULL, Year INTEGER NOT NULL,
                AuthorId INTEGER NOT NULL REFERENCES Authors(Id) ON DELETE CASCADE);
            CREATE INDEX IX_Books_AuthorId ON Books (AuthorId);
            CREATE TABLE Copies (Id INTEGER PRIMARY KEY AUTOINCREMENT,
                BookId INTEGER NOT NULL REFERENCES Books(Id) ON DELETE CASCADE);
            CREATE INDEX IX_Copies_BookId ON Copies (BookId);
            """);
    }
    protected override void Down(MigrationBuilder m)
    {
        m.DropTable("Copies");
        m.DropTable("Books");
        m.DropTable("Authors");
    }
}

