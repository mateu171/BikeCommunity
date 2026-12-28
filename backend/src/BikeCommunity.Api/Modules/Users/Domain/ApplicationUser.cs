
using Microsoft.AspNetCore.Identity;

namespace BikeCommunity.Api.Modules.Users.Domain;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;

    public bool IsDeleted { get; set; }
}
