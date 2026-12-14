using GymManagmentSystemG01.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagmentSystemG01.DataSeeding
{
    public string class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager,UserManager<ApplicationUser> userManager,ILogger logger)
        {
            if(!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if(!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser
                {
                    FristName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01000000000",
                };
                var admin = new ApplicationUser
                {

                    FristName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "desk@gym.com",
                    PhoneNumber = "01100000000",
                };
                var admin02 = new ApplicationUser
                {

                    FristName = "Aliaa",
                    LastName = "Tarek",
                    UserName = "AliaaTarek",
                    Email = "aliaatarek@gmail.com",
                    PhoneNumber = "01100000000",
                };


                var result = await userManager.CreateAsync(superAdmin, "P@sswOrd");

                if (result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                 result = await userManager.CreateAsync(Admin, "P@sswOrd");

                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");

                 result = await userManager.CreateAsync(Admin02, "P@sswOrd");

                if (result.Succeeded) await userManager.AddToRoleAsync(admin02, "Admin");

                logger.LogInformation("Seed Identity Users.");
            }
        }
    }
}
