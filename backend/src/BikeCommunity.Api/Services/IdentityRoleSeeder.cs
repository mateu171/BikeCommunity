using BikeCommunity.Api.Constants;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BikeCommunity.Api.Services;

public class IdentityRoleSeeder
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityRoleSeeder(
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task SeedAsync()
    {
        foreach (var role in ApplicationRoles.All)
        {
            if (await _roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            var result = await _roleManager.CreateAsync(
                new IdentityRole(role)
            );

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description)
                );

                throw new InvalidOperationException(
                    $"Failed to create role '{role}': {errors}"
                );
            }
        }

        var users = await _userManager.Users.ToListAsync();

        foreach (var user in users)
        {
            if (await _userManager.IsInRoleAsync(
                user,
                ApplicationRoles.User))
            {
                continue;
            }

            var result = await _userManager.AddToRoleAsync(
                user,
                ApplicationRoles.User
            );

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description)
                );

                throw new InvalidOperationException(
                    $"Failed to assign User role to user '{user.Id}': {errors}"
                );
            }
        }
    }
}
