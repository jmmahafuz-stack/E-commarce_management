using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;

namespace EcommerceMVC.Data
{
    public static class UserSeeder
    {
        // Development-only seeding of a default admin and a regular user.
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;

            var env = provider.GetService<IHostEnvironment>();
            var logger = provider.GetService<ILoggerFactory>()?.CreateLogger("UserSeeder");

            var db = provider.GetRequiredService<ApplicationDbContext>();

            // If users already exist, skip seeding. Otherwise create initial admin + test user.
            if (await db.Users.AnyAsync())
            {
                logger?.LogInformation("Users already exist in database; skipping seeding.");
                return;
            }

            try
            {
                var hasher = new PasswordHasher<Models.User>();

                // Default credentials for initial local setups (change via user-secrets/env before sharing or deploying)
                var adminEmail = "admin@gmail.com";
                var adminPassword = "Adm1n!Passw0rd#2026";

                var userEmail = "user@gmail.com";
                var userPassword = "User!Passw0rd#2026";

                if (!db.Users.Any(u => u.Email == adminEmail))
                {
                    var admin = new Models.User
                    {
                        FullName = "Administrator",
                        Email = adminEmail,
                        Role = "Admin"
                    };
                    admin.Password = hasher.HashPassword(admin, adminPassword);
                    db.Users.Add(admin);
                    await db.SaveChangesAsync();
                    logger?.LogInformation("Seeded development admin user: {Email}", adminEmail);
                }

                if (!db.Users.Any(u => u.Email == userEmail))
                {
                    var user = new Models.User
                    {
                        FullName = "Test User",
                        Email = userEmail,
                        Role = "User"
                    };
                    user.Password = hasher.HashPassword(user, userPassword);
                    db.Users.Add(user);
                    await db.SaveChangesAsync();
                    logger?.LogInformation("Seeded development regular user: {Email}", userEmail);
                }
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "An error occurred while seeding users.");
                throw;
            }
        }
    }
}
