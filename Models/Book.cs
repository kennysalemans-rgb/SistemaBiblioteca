using System.ComponentModel.DataAnnotations;

namespace LibraryBlazor.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    public bool IsCheckedOut { get; set; } = false;

    // Navigation
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
