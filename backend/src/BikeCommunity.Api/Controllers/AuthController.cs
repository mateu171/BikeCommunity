
using BikeCommunity.Api.Contracts.Auth;
using BikeCommunity.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace BikeCommunity.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            DisplayName = request.DisplayName.Trim()
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password
        );

        if (!result.Succeeded)
        {
            var errors = result.Errors
                .Select(error => new
                {
                    Field = error.Code switch
                    {
                        "DuplicateEmail" or "DuplicateUserName" => "email",
                        _ when error.Code.StartsWith("Password") => "password",
                        _ => "general"
                    },
                    error.Description
                })
                .GroupBy(error => error.Field)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray()
                );

            return BadRequest(new { errors });
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Акаунт успішно створено. Потрібно підтвердити електронну пошту.",
            email = user.Email
        });
    }
}
