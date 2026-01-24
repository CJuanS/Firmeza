using Microsoft.AspNetCore.Identity;

namespace Firmeza.Infrastructure.Identity;

public static class SeedData
{
    public static async Task SeedRolesAndAdminAsync(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Roles
        string[] roles = { "Admin", "Cliente" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Usuario admin inicial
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
    }
}