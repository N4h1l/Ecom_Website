using Microsoft.AspNetCore.Identity;
namespace Ecom.Data
{
    public class DbSeeder
    {
        public static async Task SeedDefaultData(IServiceProvider service)
        {
            var userMgr = service.GetService<UserManager<ApplicationUser>>();
            var roleMgr = service.GetService<RoleManager<IdentityRole>>();

            await roleMgr.CreateAsync(new IdentityRole(Roles.Admin.ToString()));
            await roleMgr.CreateAsync(new IdentityRole(Roles.User.ToString()));

            var admin = new ApplicationUser
            {
                UserName = "ad@gmail.com",
                Email = "ad@gmail.com",
                RealName = "Administrator",
                EmailConfirmed = true,
            };

            var userInDb = await userMgr.FindByEmailAsync(admin.Email);
            if (userInDb is null)
            {
                await userMgr.CreateAsync(admin, "Admin@123"); //Create user & password
                await userMgr.AddToRoleAsync(admin, Roles.Admin.ToString());
            }

        }
    }
}

