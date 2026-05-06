using BlogSystem.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogSystem.Database.Seed
{
    public static class AdminSeeder
    {
        public static async Task SeedAdmin(IServiceProvider servicesProvider)
        {
            var userManager = servicesProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var email = "admin@wp.pl";
            var password = "Admin123!";
            var roleName = "Admin";

            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user, password);
                if (!createResult.Succeeded) throw new Exception("Błąd tworzenia użytkownika admin");
            }

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                var addToRoleResult = await userManager.AddToRoleAsync(user, roleName);
                if (!addToRoleResult.Succeeded) throw new Exception("Błąd przypisywania roli admin");
            }

        }
    }
}
