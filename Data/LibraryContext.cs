using LibraryBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryBlazor.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed sample books
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "The Great Gatsby",       Author = "F. Scott Fitzgerald", ISBN = "978-0743273565", IsCheckedOut = false },
            new Book { Id = 2, Title = "To Kill a Mockingbird",  Author = "Harper Lee",          ISBN = "978-0061935466", IsCheckedOut = false },
            new Book { Id = 3, Title = "1984",                   Author = "George Orwell",       ISBN = "978-0451524935", IsCheckedOut = false },
            new Book { Id = 4, Title = "Pride and Prejudice",    Author = "Jane Austen",         ISBN = "978-0141439518", IsCheckedOut = false },
            new Book { Id = 5, Title = "The Catcher in the Rye", Author = "J.D. Salinger",       ISBN = "978-0316769174", IsCheckedOut = false }
        );
    }
}
