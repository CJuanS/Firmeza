using Microsoft.AspNetCore.Identity;

namespace Firmeza.Infrastructure.Data;

public static class IdentitySeed
{
    public static async Task SeedAsync(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Roles
        var roles = new[] { "Admin", "User" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Usuario Admin
        var adminEmail = "admin@firmeza.com";
        var adminPassword = "Admin123*";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(adminUser, adminPassword);
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
        // Usuario normal 
        var userEmail = "user@firmeza.com";
        var userPassword = "User123*";

        var normalUser = await userManager.FindByEmailAsync(userEmail);

        if (normalUser == null)
        {
            normalUser = new IdentityUser
            {
                UserName = userEmail,
                Email = userEmail,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(normalUser, userPassword);
            await userManager.AddToRoleAsync(normalUser, "User");
        }

    }
}