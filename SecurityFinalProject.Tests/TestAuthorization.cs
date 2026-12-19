using NUnit.Framework;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using System.Threading.Tasks;

[TestFixture]
public class TestAuthorization
{
    private static ClaimsPrincipal CreateUser(
        string role)
    {
        var identity = new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.Name, "TestUser"),
                new Claim(ClaimTypes.Role, role)
            },
            "TestAuthentication"
        );

        return new ClaimsPrincipal(identity);
    }

    private static async Task<bool> CanAccessAdmin(
        ClaimsPrincipal user)
    {
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddAuthorization();

        using var provider =
            services.BuildServiceProvider();

        var authorization =
            provider.GetRequiredService<IAuthorizationService>();

        var policy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireRole("Admin")
            .Build();

        var result = await authorization.AuthorizeAsync(
            user,
            resource: null,
            policy
        );

        return result.Succeeded;
    }

    [Test]
    public async Task AdminCanAccessDashboard()
    {
        var admin = CreateUser("Admin");

        Assert.That(
            await CanAccessAdmin(admin),
            Is.True
        );
    }

    [Test]
    public async Task RegularUserCannotAccessDashboard()
    {
        var user = CreateUser("User");

        Assert.That(
            await CanAccessAdmin(user),
            Is.False
        );
    }

    [Test]
    public async Task AnonymousUserCannotAccessDashboard()
    {
        var anonymous = new ClaimsPrincipal(
            new ClaimsIdentity()
        );

        Assert.That(
            await CanAccessAdmin(anonymous),
            Is.False
        );
    }
}