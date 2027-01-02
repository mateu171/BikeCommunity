
using System.ComponentModel.DataAnnotations;

namespace BikeCommunity.Api.Modules.Users.Contracts.Auth;

public class ResetPasswordRequest
{
    [Required(ErrorMessage = "Введіть електронну пошту.")]
    [EmailAddress(ErrorMessage = "Введіть коректну електронну пошту.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Недійсний токен скидання пароля.")]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть новий пароль.")]
    [MinLength(8, ErrorMessage = "Пароль повинен містити щонайменше 8 символів.")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Повторіть новий пароль.")]
    [Compare(
        nameof(NewPassword),
        ErrorMessage = "Паролі не збігаються."
    )]
    public string ConfirmPassword { get; set; } = string.Empty;
}
