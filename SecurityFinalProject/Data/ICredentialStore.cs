namespace SecurityFinalProject.Data;

public interface ICredentialStore
{
    Task<StoredCredentials?> FindByUsernameAsync(
        string username);
}
