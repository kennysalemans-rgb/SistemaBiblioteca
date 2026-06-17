using System.ComponentModel.DataAnnotations;

namespace LibraryBlazor.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    [Required]
    public string Role { get; set; } = "User";

    // Conveniencia para no comparar strings en todos lados
    public bool IsAdmin => Role == "Admin";

    // Navigation
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
