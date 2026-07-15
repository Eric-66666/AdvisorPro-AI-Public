using AdvisorPro.Core.Domain.IdentityEntities;
using AdvisorPro.Core.Enums;
using Microsoft.AspNetCore.Identity;

namespace AdvisorPro.Api.Seed
{
    public class IdentitySeedData
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();

            //create roles
            foreach (var roleName in Enum.GetNames(typeof(AppRoles)))
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new ApplicationRole { Name = roleName });
                }
            }

            //mock users
            string advisorEmail = "advisor@advisorpro.com";
            string advisorPassword = "Advisor123!";

            string adminEmail = "admin@advisorpro.com";
            string adminPassword = "Admin123!";

            //advisor
            var advisorUser = await userManager.FindByEmailAsync(advisorEmail);
            if (advisorUser == null)
            {
                advisorUser = new ApplicationUser
                {
                    UserName = advisorEmail,
                    Email = advisorEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(advisorUser, advisorPassword);
                if (!result.Succeeded)
                {
                    var msg = string.Join("; ", result.Errors.Select(e => e.Description));
                    throw new Exception("Failed to create seed user: " + msg);
                }
            }

            if (!await userManager.IsInRoleAsync(advisorUser, AppRoles.Advisor.ToString()))
            {
                await userManager.AddToRoleAsync(advisorUser, AppRoles.Advisor.ToString());
            }

            //admin
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (!result.Succeeded)
                {
                    var msg = string.Join("; ", result.Errors.Select(e => e.Description));
                    throw new Exception("Failed to create seed user: " + msg);
                }
            }

            if (!await userManager.IsInRoleAsync(adminUser, AppRoles.Admin.ToString()))
            {
                await userManager.AddToRoleAsync(adminUser, AppRoles.Admin.ToString());
            }
        }
    }
}
