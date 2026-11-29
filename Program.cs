using EcommerceMVC.Data;
using EcommerceMVC.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// DbContext with retry-on-failure (transient resiliency)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    ));

// Authentication + Authorization
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.Cookie.Name = "EcommerceAuth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

builder.Services.AddAuthorization(options =>
{
    // Admin policy requires Admin role
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
    
    // User policy requires User role
    options.AddPolicy("UserOnly", policy =>
        policy.RequireRole("User"));
});

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();
// Show detailed errors in Development to help diagnose DB/connectivity issues
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Ensure database is created and migrations are applied on startup. Log and rethrow on failure so the error is visible.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = services.GetRequiredService<ApplicationDbContext>();

        // Try to open a connection explicitly to provide clear diagnostics
        try
        {
            var conn = db.Database.GetDbConnection();
            logger.LogInformation("Attempting to open DB connection to {DataSource} / {Database}", conn.DataSource, conn.Database);
            conn.Open();
            conn.Close();
            logger.LogInformation("Database connection successful.");
        }
        catch (Exception connEx)
        {
            logger.LogError(connEx, "Failed to open database connection. Check connection string and SQL Server instance.");
            // Don't rethrow — continue startup so diagnostics endpoints are available to help debug.
        }

        // In Development: create and apply migrations automatically to simplify local setup (LocalDB will be created if missing).
        if (app.Environment.IsDevelopment())
        {
            try
            {
                logger.LogInformation("Development environment detected. Ensuring database is created and migrations are applied.");
                db.Database.Migrate();

                await EcommerceMVC.Data.UserSeeder.SeedAsync(services);

                // Ensure there are some categories for admins to select when creating products
                if (!db.Categories.Any())
                {
                    db.Categories.AddRange(
                        new Category { Name = "Electronics" },
                        new Category { Name = "Books" },
                        new Category { Name = "Clothing" }
                    );
                    await db.SaveChangesAsync();
                    logger.LogInformation("Seeded default categories for development.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while applying migrations or seeding data.");
                // Do not throw — allow app to start for debugging
            }
        }
        else
        {
            // In non-development environments, only run migrations if DB is reachable to avoid accidental CREATE DATABASE operations
            try
            {
                if (db.Database.CanConnect())
                {
                    logger.LogInformation("Database reachable. Applying migrations.");
                    db.Database.Migrate();

                    try
                    {
                        await EcommerceMVC.Data.UserSeeder.SeedAsync(services);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "An error occurred while seeding users.");
                        // continue startup
                    }
                }
                else
                {
                    logger.LogWarning("Database not reachable. Skipping automatic migrations. Ensure the target database is attached and the connection string is correct.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while trying to migrate the database.");
                // continue startup
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An unexpected error occurred while initializing database services.");
        // Do not rethrow so the app can start and you can inspect diagnostics
    }
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
