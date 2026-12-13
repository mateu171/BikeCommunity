
using Microsoft.AspNetCore.Identity;

namespace BikeCommunity.Api.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}
