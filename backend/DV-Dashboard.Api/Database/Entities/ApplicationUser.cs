using DvDashboard.Api.Database.Entities;
using Microsoft.AspNetCore.Identity;

namespace DvDashboard.Database.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string Name { get; set; }
    public CookingGroup? CookingGroup { get; set; }
}
