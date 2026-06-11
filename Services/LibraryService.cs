using LibraryBlazor.Data;
using LibraryBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryBlazor.Services;

public class LibraryService
{
    private readonly LibraryContext _context;
    private const int BorrowLimit = 3;

    public LibraryService(LibraryContext context)
    {
        _context = context;
    }

    // ── Get all books ──────────────────────────────────────────────────────
    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await _context.Books.OrderBy(b => b.Title).ToListAsync();
    }

    // ── Search by title ────────────────────────────────────────────────────
    public async Task<Book?> SearchBookByTitleAsync(string title)
    {
        return await _context.Books
            .FirstOrDefaultAsync(b => b.Title.ToLower().Contains(title.ToLower()));
    }

    // ── Check out a book ───────────────────────────────────────────────────
    public async Task<(bool Success, string Message)> CheckOutBookAsync(int bookId, int userId)
    {
        int activeLoans = await _context.Loans
            .CountAsync(l => l.UserId == userId && l.ReturnDate == null);

        if (activeLoans >= BorrowLimit)
            return (false, $"Borrow limit reached ({BorrowLimit} books). Please return a book first.");

        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
            return (false, "Book not found.");

        if (book.IsCheckedOut)
            return (false, $"\"{book.Title}\" is already checked out.");

        book.IsCheckedOut = true;

        _context.Loans.Add(new Loan
        {
            BookId = bookId,
            UserId = userId,
            LoanDate = DateTime.Now
        });

        await _context.SaveChangesAsync();
        return (true, $"\"{book.Title}\" has been checked out successfully.");
    }

    // ── Return a book ──────────────────────────────────────────────────────
    public async Task<(bool Success, string Message)> ReturnBookAsync(int bookId, int userId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
            return (false, "Book not found.");

        if (!book.IsCheckedOut)
            return (false, $"\"{book.Title}\" is not currently checked out.");

        var loan = await _context.Loans
            .FirstOrDefaultAsync(l => l.BookId == bookId && l.UserId == userId && l.ReturnDate == null);

        if (loan == null)
            return (false, "No active loan found for this book and user.");

        book.IsCheckedOut = false;
        loan.ReturnDate = DateTime.Now;

        await _context.SaveChangesAsync();
        return (true, $"\"{book.Title}\" has been returned successfully.");
    }

    // ── Add a book ─────────────────────────────────────────────────────────
    public async Task AddBookAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
    }

    // ── Get active loan count for a user ───────────────────────────────────
    public async Task<int> GetActiveLoanCountAsync(int userId)
    {
        return await _context.Loans
            .CountAsync(l => l.UserId == userId && l.ReturnDate == null);
    }

    public int GetBorrowLimit() => BorrowLimit;

    // ── CRUD Usuarios ──────────────────────────────────────────────────────

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users.OrderBy(u => u.Name).ToListAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }

    public async Task<(bool Success, string Message)> CreateUserAsync(User user)
    {
        bool emailExists = await _context.Users
            .AnyAsync(u => u.Email.ToLower() == user.Email.ToLower());

        if (emailExists)
            return (false, $"El correo \"{user.Email}\" ya está registrado.");

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return (true, "Usuario creado correctamente.");
    }

    public async Task<(bool Success, string Message)> UpdateUserAsync(User updated)
    {
        var user = await _context.Users.FindAsync(updated.Id);
        if (user == null)
            return (false, "Usuario no encontrado.");

        user.Name = updated.Name;
        user.Email = updated.Email;

        await _context.SaveChangesAsync();
        return (true, "Usuario actualizado correctamente.");
    }

    public async Task<(bool Success, string Message)> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return (false, "Usuario no encontrado.");

        bool hasActiveLoans = await _context.Loans
            .AnyAsync(l => l.UserId == id && l.ReturnDate == null);

        if (hasActiveLoans)
            return (false, "No se puede eliminar: el usuario tiene préstamos activos.");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return (true, "Usuario eliminado correctamente.");
    }
}