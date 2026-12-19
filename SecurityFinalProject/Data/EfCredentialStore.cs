using Microsoft.EntityFrameworkCore;

namespace SecurityFinalProject.Data;

public class EfCredentialStore : ICredentialStore
{
    private readonly ApplicationDbContext _context;

    public EfCredentialStore(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StoredCredentials?> FindByUsernameAsync(
        string username)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
        {
            return null;
        }

        return new StoredCredentials(
            user.UserId,
            user.Username,
            user.PasswordHash,
            user.Role
        );
    }
}