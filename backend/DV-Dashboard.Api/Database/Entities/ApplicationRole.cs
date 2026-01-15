using Microsoft.AspNetCore.Identity;

namespace DvDashboard.Database.Entities;

public class ApplicationRole: IdentityRole<Guid>
{
    public ApplicationRole(string roleName) : base(roleName)
    {
    }

    public ApplicationRole() : base()
    {
    }
}
