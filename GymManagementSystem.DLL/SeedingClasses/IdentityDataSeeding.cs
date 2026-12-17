using GymManagementSystem.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.SeedingClasses
{
    public static class IdentityDataSeeding
    {
        public static async Task IdentitySeedingData(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole>roleManager,
            ILogger logger,
            CancellationToken ct = default
            )
        {
            try
            {

                if (!roleManager.Roles.Any())
                {
                    var rols = new List<IdentityRole>{
                        new IdentityRole("SuperAdmin"),
                        new IdentityRole("Admin")

                    };
                    foreach (var ro in rols)
                    {
                        if (!await roleManager.RoleExistsAsync(ro.Name!))
                        {
                            var roleResult = await roleManager.CreateAsync(ro);
                            if (!roleResult.Succeeded)
                            {

                                logger.LogError($"Failed To Add {ro.Name}  {string.Join(", ", roleResult.Errors.Select(e => e.Description))} ");

                            }
                        }
                    }
                }
                    if (!userManager.Users.Any())
                    {
                        var superAdminUser =new ApplicationUser()
                        {
                            FirstName="Hassan",
                            LastName="Elhadyy",
                            UserName="HassanElhady",
                            Email= "elhadyo424@gmail.com",
                            PhoneNumber="01143649085"
                        } ;
                    if (!userManager.Users.Any(u => u.UserName == superAdminUser.UserName))
                    {
                        var superAdminResult = await userManager.CreateAsync(superAdminUser, "O0a19695#0");
                        if (superAdminResult.Succeeded)
                        {
                            await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");

                        }
                        else
                        {
                            logger.LogError(
                                $"Failed to create SuperAdmin: {string.Join(", ", superAdminResult.Errors.Select(e => e.Description))}"
                            );
                        }
                    }
                        var Admin = new ApplicationUser()
                        {
                            FirstName = "Momen",
                            LastName = "Gendia",
                            UserName = "MomenGendia",
                            Email = "Gendia@gmail.com",
                            PhoneNumber = "012552558"
                        };
                    if (!userManager.Users.Any(u => u.UserName == Admin.UserName))
                    {
                        var AdminResult = await userManager.CreateAsync(Admin, "O0a19695#0");
                        if (AdminResult.Succeeded)
                        {
                            await userManager.AddToRoleAsync(Admin, "Admin");

                        }
                        else
                        {
                            logger.LogError(
                                $"Failed to create Admin: {string.Join(", ", AdminResult.Errors.Select(e => e.Description))}"
                            );
                        }
                    }
                        logger.LogInformation(
                            $"Succsess to create SuperAdmin {superAdminUser} and Admin {Admin}"
                        );


                    }

                
            }
            catch (Exception ex) {
                logger.LogError(ex, "Identity seeding Data Failed!");
            }

        }
    }
}
