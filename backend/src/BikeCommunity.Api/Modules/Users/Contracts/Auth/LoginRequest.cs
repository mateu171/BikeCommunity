
using System.ComponentModel.DataAnnotations;

namespace BikeCommunity.Api.Modules.Users.Contracts.Auth;

public class LoginRequest
{
    [Required(ErrorMessage = "Введіть електронну пошту.")]
    [EmailAddress(ErrorMessage = "Некоректна електронна пошта.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль.")]
    public string Password { get; set; } = string.Empty;
}

