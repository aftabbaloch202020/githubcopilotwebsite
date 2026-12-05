using Microsoft.AspNetCore.Identity;

namespace githubcopilotwebsite.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roles = new[] { "Administrator", "Receptionist", "Doctor", "Pharmacist", "Accountant" };
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in roles)
            if (!await roleManager.RoleExistsAsync(role)) await roleManager.CreateAsync(new IdentityRole(role));

        var email = configuration["AdminUser:Email"];
        var password = configuration["AdminUser:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Administrator");
        }

        if (configuration.GetValue<bool>("SeedDemoData"))
            await DemoDataSeeder.SeedAsync(services.GetRequiredService<ApplicationDbContext>());
    }
}
