using GymManagementDAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace GymManagementDAL.Data.DataSeed
{
    public static class IdentityDbContextSeeding
    {
        public static bool SeedData(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            try
            {
                var hasUsers = userManager.Users.Any();
                var hasRoles = roleManager.Roles.Any();
                if (hasUsers && hasRoles) return false;

                if (!hasRoles)
                {
                    var Roles = new List<IdentityRole>()
                    {
                        new(){Name = "SuperAdmin"},
                        new(){Name = "Admin"}

                    };
                    foreach (var role in Roles)
                    {
                        if (!roleManager.RoleExistsAsync(role.Name!).Result) // Result make it Sync
                            roleManager.CreateAsync(role).Wait();
                    }
                    // it save changes by itself
                }

                if (!hasUsers)
                {
                    var mainAdmin = new ApplicationUser
                    {
                        FirstName = "Ali",
                        LastName = "Azzam",
                        UserName = "AliAzzam",
                        PhoneNumber = "01141581145",
                        Email = "alihesham20@gmail.com"
                    };
                    userManager.CreateAsync(mainAdmin, "P@ssw0rd").Wait(); // Wait for Async
                    userManager.AddToRoleAsync(mainAdmin, "SuperAdmin").Wait();


                    var admin = new ApplicationUser
                    {
                        FirstName = "Ahmed",
                        LastName = "Salah",
                        UserName = "AhmedSalah",
                        PhoneNumber = "01090909426",
                        Email = "ahmedsalah20@gmail.com"
                    };
                    userManager.CreateAsync(admin, "P@ssw0rd").Wait(); // Wait for Async
                    userManager.AddToRoleAsync(admin, "Admin").Wait();
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seed Failed : {ex}");
                return false;
            }
        }
    }
}
