using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogSystem.Database.Seed
{
    public static class RoleSeeder
    {
        public static async Task SeedRoles(IServiceProvider servicesProvider)
        {
            var roleManager = servicesProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = ["Admin", "Author", "User", "Guest"];

            foreach (var role in roles) { 
                if(!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(role));

                    if(!result.Succeeded)
                    {
                        throw new Exception($"Failed to create role {role}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }
    }
}
