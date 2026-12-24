using GymManagementSystem.DAL.Applications;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GymManagementSystem.DAL.DataSeed
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityDataAsync(RoleManager<IdentityRole> roleManager,UserManager<ApplicationUser> userManager,ILogger logger)
        {
            try
            {
                var hasUsers = await userManager.Users.AnyAsync();
                var hasRoles = await roleManager.Roles.AnyAsync();

                if (hasUsers&&hasRoles)
                {
                    logger.LogInformation("User and Roles already exist");
                    return;
                }

                if (!hasRoles)
                {
                    var roles = new List<IdentityRole>
                    {
                        new IdentityRole("SuperAdmin"),
                        new IdentityRole("Admin")
                    };

                    foreach (var role in roles)
                    {
                        if(! await roleManager.RoleExistsAsync(role.Name!))
                        {
                            var result = await roleManager.CreateAsync(role);
                            if (!result.Succeeded)
                            {
                                logger.LogError("Failed to create role");
                            }
                        }
                    }
                }
                if (!hasUsers)
                {
                    var MainAdmin = new ApplicationUser()
                    {
                        FirstName = "Ziad",
                        LastName = "Amr",
                        Email = "ZiadAmr@gmail.com.",
                        UserName = "ZiadAmr",
                        PhoneNumber = "01234567890"
                    };

                var SuperadminResult = await userManager.CreateAsync(MainAdmin, "P@ssw0rd");
                if (SuperadminResult.Succeeded)
                    {
                        logger.LogInformation("User {UserName} created successfully", MainAdmin.UserName);
                        var adminRoleResilt = await userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");
                        if (adminRoleResilt.Succeeded)
                            logger.LogInformation("User {UserName} added to role SuperAdmin", MainAdmin.UserName);
                        else
                            logger.LogError("Failed to add user {UserName} to role SuperAdmin ", MainAdmin.UserName);
                    }
                else
                    logger.LogError("Failed to create user MainAdmin");

                    var Admin = new ApplicationUser()
                    {   
                        FirstName = "Ahmed",
                        LastName = "Omar",
                        Email = "AhmedOmar@gmail.com.",
                        UserName = "AhmedOmar",
                        PhoneNumber = "01234567800"
                    };
                    var adminResult = await userManager.CreateAsync(Admin, "P@ssw0rd");
                    if (adminResult.Succeeded)
                    {
                        logger.LogInformation("User {UserAdmin} created successfuly", Admin.UserName);
                        var adminRoleResult = await userManager.AddToRoleAsync(Admin, "Admin");
                        if (adminRoleResult.Succeeded)
                            logger.LogInformation("User {UserName} added to role Admin", Admin.UserName);
                        else
                            logger.LogError("Failed to add user {UserName} to role Admin ", Admin.UserName);
                    }
                    else
                        logger.LogError("Failed to create user Admin");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error while seeding identity data.");
            }
        }
    }
}
