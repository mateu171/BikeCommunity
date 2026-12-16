
using System.ComponentModel.DataAnnotations;

namespace BikeCommunity.Api.Contracts.Auth;

public class ForgotPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
