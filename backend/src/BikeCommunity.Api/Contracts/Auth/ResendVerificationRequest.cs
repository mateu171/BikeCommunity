
using System.ComponentModel.DataAnnotations;

namespace BikeCommunity.Api.Contracts.Auth;

public class ResendVerificationRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
