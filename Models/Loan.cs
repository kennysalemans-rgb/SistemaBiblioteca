using System.ComponentModel.DataAnnotations;

namespace LibraryBlazor.Models;

public class Loan
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime LoanDate { get; set; } = DateTime.Now;
    public DateTime? ReturnDate { get; set; }

    public bool IsReturned => ReturnDate.HasValue;
}
