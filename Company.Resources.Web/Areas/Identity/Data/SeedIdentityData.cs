using Microsoft.AspNetCore.Identity;

namespace Company.Resources.Web.Areas.Identity.Data;

public static class SeedIdentityData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<CompanyResourcesWebUser>>();

        string[] roles = { "Admin", "User" };

        foreach (var r in roles)
        {
            if (!await roleManager.RoleExistsAsync(r))
                await roleManager.CreateAsync(new IdentityRole(r));
        }

        var adminEmail = "admin1@example.com";
        var adminPass = "Admin1234!";

        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new CompanyResourcesWebUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, adminPass);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
