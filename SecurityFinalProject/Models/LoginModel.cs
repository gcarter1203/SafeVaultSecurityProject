using System.ComponentModel.DataAnnotations;

namespace SecurityFinalProject.Models;
//This model collects the username and password submitted during login.
public class LoginModel
{
    [Required]
    public string Username { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}