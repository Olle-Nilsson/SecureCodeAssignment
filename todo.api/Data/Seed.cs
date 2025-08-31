using System;
using Microsoft.AspNetCore.Identity;
using todo.api.Entities;

namespace todo.api.Data;

public static class Seed
{
    public static async Task SeedData(DbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        if (!roleManager.Roles.Any())
        {
            var roles = new List<IdentityRole>
            {
                new(){ Name = "Admin", NormalizedName = "ADMIN" },
                new(){ Name = "User", NormalizedName = "User" }
            };

            foreach (var role in roles)
            {
                await roleManager.CreateAsync(role);
            }
        }

        if (!userManager.Users.Any())
        {
            var users = new List<User>
            {
                new(){FirstName="Admin", LastName="Admin", UserName="Admin@gmail.com", Email="Admin@gmail.com" },
                new(){FirstName="User", LastName="User", UserName="User@gmail.com", Email="User@gmail.com" },
            };

            await userManager.CreateAsync(users[0], "Password01!");
            await userManager.AddToRoleAsync(users[0], "Admin");

            await userManager.CreateAsync(users[1], "Password01!");
            await userManager.AddToRoleAsync(users[1], "User");
        }

        if (!context.TodoItems.Any())
        {
            var todoItems = new List<TodoItem>
            {
                new(){ Value = "Test1" },
                new(){ Value = "Test2" },
            };

            context.TodoItems.AddRange(todoItems);
            await context.SaveChangesAsync();
        }
    }
}
