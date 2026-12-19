using SecurityFinalProject.Data;
using SecurityFinalProject.Models;

namespace SecurityFinalProject.Services;

public class AuthenticationService
{
    private readonly ICredentialStore _store;
    private readonly PasswordService _passwordService;

    public AuthenticationService(
        ICredentialStore store,
        PasswordService passwordService)
    {
        _store = store;
        _passwordService = passwordService;
    }

    public async Task<AuthenticatedUser?> AuthenticateAsync(
        string username,
        string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrEmpty(password))
        {
            return null;
        }

        var user = await _store.FindByUsernameAsync(
            username.Trim()
        );

        if (user == null)
            return null;

        bool passwordMatches =
            _passwordService.VerifyPassword(
                password,
                user.PasswordHash
            );

        if (!passwordMatches)
            return null;

        if (user.Role != "Admin" &&
            user.Role != "User")
        {
            return null;
        }

        return new AuthenticatedUser(
            user.UserId,
            user.Username,
            user.Role
        );
    }
}

//The user submits a username and password.
//SafeVault retrieves the corresponding stored credentials.
//BCrypt verifies the submitted password.
//If verification succeeds, SafeVault returns the authenticated user's identity and role.
//If verification fails, authentication is denied.