using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GymManagement.DAL.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityDataAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger logger
            , CancellationToken ct = default)
        {
            try
            {
                var hasUsers = await userManager.Users.AnyAsync();
                var hasRoles = await roleManager.Roles.AnyAsync();

                if (hasUsers && hasRoles) return;

                if (!hasRoles)
                {
                    var roles = new List<IdentityRole>()
                {
                    new IdentityRole("SuperAdmin"),
                    new IdentityRole("Admin"),
                };

                    foreach (var item in roles)
                    {
                        await roleManager.CreateAsync(item);

                    }
                }

                if (!hasUsers)
                {
                    var superAdmin = new ApplicationUser()
                    {
                        FirstName = "Taha",
                        LastName = "Ahmed",
                        UserName = "Taha",
                        Email = "Taha@hotmail.com",
                        PhoneNumber = "01123456789"
                    };
                    await userManager.CreateAsync(superAdmin, "P@$$w0rd");
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                    var Admin = new ApplicationUser()
                    {
                        FirstName = "Ali",
                        LastName = "Ahmed",
                        UserName = "Ali",
                        Email = "Ali@hotmail.com",
                        PhoneNumber = "01123456789"
                    };
                    await userManager.CreateAsync(Admin, "Admin@123");
                    await userManager.AddToRoleAsync(Admin, "Admin");

                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                return;
            }

        }
    }
}
