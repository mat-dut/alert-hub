using IncidentManagmentSystem.Server.Models;
using IncidentManagmentSystem.Server.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IncidentManagmentSystem.Server.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        // Zastosuj migracje
        await context.Database.MigrateAsync();

        // Sprawdź czy istnieje administrator
        var adminExists = await context.Users.AnyAsync(u => u.Role == UserRole.Administrator);

        if (!adminExists)
        {
            logger.LogInformation("Brak administratora w systemie. Tworzenie domyślnego konta admina...");

            var admin = new User
            {
                UserName = "admin@alerthub.local",
                Email = "admin@alerthub.local",
                FirstName = "Admin",
                LastName = "System",
                Role = UserRole.Administrator,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, "Admin123!");

            if (result.Succeeded)
            {
                logger.LogInformation("Domyślne konto administratora zostało utworzone.");
                logger.LogWarning("===========================================");
                logger.LogWarning("DOMYŚLNE DANE LOGOWANIA ADMINISTRATORA:");
                logger.LogWarning("Email: admin@alerthub.local");
                logger.LogWarning("Hasło: Admin123!");
                logger.LogWarning("ZMIEŃ HASŁO PO PIERWSZYM LOGOWANIU!");
                logger.LogWarning("===========================================");
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                logger.LogError("Nie udało się utworzyć konta administratora: {Errors}", errors);
            }
        }
    }
}
