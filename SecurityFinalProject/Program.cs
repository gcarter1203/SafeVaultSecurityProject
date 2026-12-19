using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using SecurityFinalProject.Data;
using SecurityFinalProject.Services;
using Microsoft.EntityFrameworkCore;

// ========================================
// STEP 1: Create the Web Application
// ========================================

var builder = WebApplication.CreateBuilder(args);

// Enable MVC controllers and Razor views
builder.Services.AddControllersWithViews();


// ========================================
// STEP 2: Register SafeVault Services
// ========================================

// Password hashing and verification
builder.Services.AddScoped<PasswordService>();

// User authentication
builder.Services.AddScoped<
    SecurityFinalProject.Services.AuthenticationService>();

// Configure EF Core in-memory storage
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseInMemoryDatabase("SafeVaultDb");
});

// Register credential storage
builder.Services.AddScoped<ICredentialStore, EfCredentialStore>();



// ========================================
// STEP 3: Configure Authentication
// ========================================

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Login page
        options.LoginPath = "/Account/Login";

        // Unauthorized access page
        options.AccessDeniedPath = "/Account/Denied";

        // Secure cookie settings
        options.Cookie.Name = "SafeVault.Auth";
        options.Cookie.HttpOnly = true;

        options.Cookie.SecurePolicy =
            CookieSecurePolicy.Always;

        options.Cookie.SameSite =
            SameSiteMode.Lax;

        // Session expiration
        options.ExpireTimeSpan =
            TimeSpan.FromMinutes(30);

        options.SlidingExpiration = true;
    });


// ========================================
// STEP 4: Configure Authorization
// ========================================

builder.Services.AddAuthorization(options =>
{
    // Require authentication by default.
    // Public controller actions must use
    // [AllowAnonymous].

    options.FallbackPolicy =
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
});


// ========================================
// STEP 5: Build the Application
// ========================================

var app = builder.Build();

// Initialize a development-only administrator.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    var passwordService = scope.ServiceProvider
        .GetRequiredService<PasswordService>();

    var username = app.Configuration["SeedAdmin:Username"];
    var password = app.Configuration["SeedAdmin:Password"];

    if (!string.IsNullOrWhiteSpace(username) &&
        !string.IsNullOrWhiteSpace(password) &&
        !context.Users.Any(u => u.Username == username))
    {
        context.Users.Add(new UserCredential
        {
            Username = username,
            PasswordHash = passwordService.HashPassword(password),
            Role = "Admin"
        });

        context.SaveChanges();
    }

    // ========================================
    // Create a regular development test user
    // ========================================

    var testUsername =
        app.Configuration["SeedUser:Username"];

    var testPassword =
        app.Configuration["SeedUser:Password"];

    if (!string.IsNullOrWhiteSpace(testUsername) &&
        !string.IsNullOrWhiteSpace(testPassword) &&
        !context.Users.Any(u => u.Username == testUsername))
    {
        context.Users.Add(new UserCredential
        {
            Username = testUsername,
            PasswordHash = passwordService.HashPassword(testPassword),
            Role = "User"
        });

        context.SaveChanges();
}
}


// ========================================
// STEP 6: Configure Error Handling
// ========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}


// ========================================
// STEP 7: Configure Middleware
// ========================================

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Enable static files
app.UseStaticFiles();

// Enable routing
app.UseRouting();

// IMPORTANT: Authentication must run
// before authorization.
app.UseAuthentication();

app.UseAuthorization();


// ========================================
// STEP 8: Configure Application Routes
// ========================================

// Generic error response
app.MapGet("/error", () =>
    Results.Problem("An unexpected error occurred.")
).AllowAnonymous();

// Default page is the login page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}"
);


// ========================================
// STEP 9: Start SafeVault
// ========================================

app.Run();