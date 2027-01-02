
using System.ComponentModel.DataAnnotations;

namespace BikeCommunity.Api.Modules.Users.Contracts.Auth;

public class RegisterRequest
{
    [Required(ErrorMessage = "Введіть ім'я.")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Ім'я повинно містити від 2 до 50 символів.")]
    public string DisplayName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть електронну пошту.")]
    [EmailAddress(ErrorMessage = "Введіть коректну електронну пошту.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль.")]
    [MinLength(8, ErrorMessage = "Пароль повинен містити мінімум 8 символів.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Підтвердіть пароль.")]
    [Compare(nameof(Password),
        ErrorMessage = "Паролі не збігаються.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

