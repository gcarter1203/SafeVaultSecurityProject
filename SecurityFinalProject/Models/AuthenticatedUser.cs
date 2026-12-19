namespace SecurityFinalProject.Models;

public record AuthenticatedUser(
    int UserId,
    string Username,
    string Role
);

//This object represents an authenticated user without exposing their password hash.