using back.DataBase;
using back.models;
using Microsoft.AspNetCore.Identity;

namespace back.infrastructure;

public static class IdentitySeeder
{
    public static async Task SeedIdentityAsync(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<Context>();
            context.Database.EnsureCreated();
            
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Inicializando roles y usuarios...");
            
            // Seed de roles y usuario admin
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole<int>("Admin"));
                logger.LogInformation("Rol 'Admin' creado");
            }
            
            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole<int>("User"));
                logger.LogInformation("Rol 'User' creado");
            }
            
            var adminUser = await userManager.FindByEmailAsync("admin@admin.com");
            if (adminUser == null)
            {
                adminUser = new User 
                { 
                    UserName = "admin@admin.com", 
                    Email = "admin@admin.com",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    logger.LogInformation("Usuario admin creado correctamente");
                }
                else
                {
                    logger.LogError("Error al crear usuario admin: {Errors}", 
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            
            var normalUser = await userManager.FindByEmailAsync("user@user.com");
            if (normalUser == null)
            {
                normalUser = new User 
                { 
                    UserName = "user@user.com", 
                    Email = "user@user.com",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(normalUser, "User123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(normalUser, "User");
                    logger.LogInformation("Usuario normal creado correctamente");
                }
                else
                {
                    logger.LogError("Error al crear usuario normal: {Errors}", 
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            
            logger.LogInformation("Roles y usuarios inicializados correctamente");
        }
    }
}
