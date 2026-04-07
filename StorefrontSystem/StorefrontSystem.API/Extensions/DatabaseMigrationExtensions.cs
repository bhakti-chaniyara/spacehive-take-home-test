using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StorefrontSystem.Data;
using StorefrontSystem.Data.Identity;
using StorefrontSystem.Entity.Identity;

namespace StorefrontSystem.API.Extensions;

public static class DatabaseMigrationExtensions
{
    public static async Task MigrateDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<Program>>();
        
        try
        {
            var context = services.GetRequiredService<StoreContext>();
            var identityContext = services.GetRequiredService<AppIdentityDbContext>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            
            await context.Database.MigrateAsync();
            await identityContext.Database.MigrateAsync();
            await StoreContextSeed.SeedAsync(context);
            await AppIdentityDbContextSeed.SeedUsersAsync(userManager, roleManager);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured during migration");
        }
    }
}