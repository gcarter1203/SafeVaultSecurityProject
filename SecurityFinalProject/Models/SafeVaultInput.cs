using System.ComponentModel.DataAnnotations;

namespace SecurityFinalProject.Models;
public class SafeVaultInput
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    [RegularExpression(
        @"^[a-zA-Z0-9_]+$",
        ErrorMessage = "Invalid username characters."
    )]
    public string Username { get; set; } = "";

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = "";
}