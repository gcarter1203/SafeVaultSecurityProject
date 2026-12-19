using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using System.Text.Encodings.Web;

using SecurityFinalProject.Models;
using SecurityFinalProject.Services;
using SecurityFinalProject.Data;

[TestFixture]
public class TestInputValidation
{
    [Test]
    public void TestForSQLInjection()
    {
        string maliciousInput = "admin' OR '1'='1";

        var input = new SafeVaultInput
        {
            Username = maliciousInput,
            Email = "admin@example.com"
        };

        bool isValid = InputValidator.Validate(input);

        Assert.That(isValid, Is.False);
    }

    [Test]
    public void TestForXSS()
    {
        string maliciousInput = "<script>alert('XSS')</script>";

        var input = new SafeVaultInput
        {
            Username = maliciousInput,
            Email = "test@example.com"
        };

        bool isValid = InputValidator.Validate(input);

        Assert.That(isValid, Is.False);
    }

    [Test]
    public void TestValidUsername()
    {
        var input = new SafeVaultInput
        {
            Username = "John_123",
            Email = "john@example.com"
        };

        Assert.That(
            InputValidator.Validate(input),
            Is.True
        );
    }

    [Test]
    public void TestInvalidEmail()
    {
        var input = new SafeVaultInput
        {
            Username = "John123",
            Email = "invalid-email"
        };

        Assert.That(
            InputValidator.Validate(input),
            Is.False
        );
    }

    [Test]
    public async Task TestCredentialLookupRejectsUnexpectedUsername()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ApplicationDbContext(options);

        context.Users.Add(new UserCredential
        {
            UserId = 1,
            Username = "admin",
            PasswordHash = "test-hash",
            Role = "Admin"
        });

        await context.SaveChangesAsync();

        var store = new EfCredentialStore(context);

        string unexpectedUsername = "admin' OR '1'='1";

        var result = await store.FindByUsernameAsync(
            unexpectedUsername
        );

        Assert.That(result, Is.Null);

        var validResult = await store.FindByUsernameAsync("admin");

        Assert.That(validResult, Is.Not.Null);
        Assert.That(validResult!.Username, Is.EqualTo("admin"));
    }

    [Test]
    public void TestXSSEncoding()
    {
        string maliciousInput =
            "<script>alert('XSS')</script>";

        string encoded =
            HtmlEncoder.Default.Encode(maliciousInput);

        Assert.That(
            encoded,
            Does.Not.Contain("<script>")
        );

        Assert.That(
            encoded,
            Does.Contain("&lt;")
        );
    }
}