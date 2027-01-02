using System.ComponentModel.DataAnnotations;

namespace BikeCommunity.Api.Modules.Users.Contracts.Auth;

public class ResendVerificationRequest
{
    [Required(ErrorMessage = "Введіть електронну пошту.")]
    [EmailAddress(ErrorMessage = "Введіть коректну електронну пошту.")]
    public string Email { get; set; } = string.Empty;
}
