using System.ComponentModel.DataAnnotations;

namespace BikeCommunity.Api.Modules.Users.Contracts.Auth;

public class VerifyEmailRequest
{
    [Required(ErrorMessage = "Введіть електронну пошту.")]
    [EmailAddress(ErrorMessage = "Введіть коректну електронну пошту.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть код підтвердження.")]
    [StringLength(
        6,
        MinimumLength = 6,
        ErrorMessage = "Код підтвердження повинен містити 6 цифр."
    )]
    [RegularExpression(
        @"^\d{6}$",
        ErrorMessage = "Код підтвердження повинен містити лише 6 цифр."
    )]
    public string Code { get; set; } = string.Empty;
}
