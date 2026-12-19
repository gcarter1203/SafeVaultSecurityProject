namespace SecurityFinalProject.Data;

public record StoredCredentials(
    int UserId,
    string Username,
    string PasswordHash,
    string Role
);