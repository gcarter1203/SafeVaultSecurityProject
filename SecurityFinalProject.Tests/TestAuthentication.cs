using NUnit.Framework;
using SecurityFinalProject.Services;
using SecurityFinalProject.Data;

[TestFixture]
public class TestAuthentication
{
    private PasswordService _passwordService = null!;

    [SetUp]
    public void Setup()
    {
        _passwordService = new PasswordService();
    }

    [Test]
    public void TestPasswordHashing()
    {
        string password = "SecurePassword123!";

        string hash =
            _passwordService.HashPassword(password);

        Assert.That(hash, Is.Not.EqualTo(password));
    }

    [Test]
    public void TestValidPassword()
    {
        string password = "SecurePassword123!";

        string hash =
            _passwordService.HashPassword(password);

        Assert.That(
            _passwordService.VerifyPassword(
                password,
                hash
            ),
            Is.True
        );
    }

    [Test]
    public void TestInvalidPassword()
    {
        string hash =
            _passwordService.HashPassword(
                "CorrectPassword123!"
            );

        Assert.That(
            _passwordService.VerifyPassword(
                "WrongPassword123!",
                hash
            ),
            Is.False
        );
    }

    [Test]
    public async Task TestInvalidLogin()
    {
        var fakeStore = new FakeCredentialStore();

        var service = new AuthenticationService(
            fakeStore,
            _passwordService
        );

        var result = await service.AuthenticateAsync(
            "UnknownUser",
            "WrongPassword123!"
        );

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task TestAdminLogin()
    {
        var hash = _passwordService.HashPassword(
            "SecurePassword123!"
        );

        var fakeStore = new FakeCredentialStore(
            new StoredCredentials(
                1,
                "AdminUser",
                hash,
                "Admin"
            )
        );

        var service = new AuthenticationService(
            fakeStore,
            _passwordService
        );

        var result = await service.AuthenticateAsync(
            "AdminUser",
            "SecurePassword123!"
        );

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Role, Is.EqualTo("Admin"));
    }

    private class FakeCredentialStore : ICredentialStore
    {
        private readonly StoredCredentials? _user;

        public FakeCredentialStore(
            StoredCredentials? user = null)
        {
            _user = user;
        }

        public Task<StoredCredentials?>
            FindByUsernameAsync(string username)
        {
            var result =
                _user?.Username == username
                    ? _user
                    : null;

            return Task.FromResult(result);
        }
    }
}
