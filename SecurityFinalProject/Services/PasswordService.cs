namespace SecurityFinalProject.Services;

public class PasswordService
{
    public string HashPassword(string password)//hashes password
    {
        ArgumentNullException.ThrowIfNull(password);

        return BCrypt.Net.BCrypt.HashPassword(
            password,
            workFactor: 12
        );
    }

    public bool VerifyPassword(//checks if password matches hashed password
        string password,
        string hashedPassword)
    {
        if (string.IsNullOrEmpty(password) ||
            string.IsNullOrEmpty(hashedPassword))
        {
            return false;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(
                password,
                hashedPassword
            );
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }
}