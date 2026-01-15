using DvDashboard.Api.Database.Entities;
using DvDashboard.Database.Entities;

namespace DvDashboard.Api.Services.Interfaces;

public interface IUsersService
{
    Task<ApplicationUser> GetByIdAsync(Guid id);
    List<ApplicationUser> GetAll();
    Task AddAsync(ApplicationUser user);
    Task UpdateAsync(ApplicationUser user);
    Task AddToRolesAsync(Guid id, List<Guid> roles, Guid? cookingGroupId);
    Task<List<ApplicationRole>> GetRolesForUserAsync(Guid userId);
    Task DeleteAsync(Guid id);
    Task ResendConfirmationLink(Guid id);
    Task SendForgotPasswordLinkAsync(string email);
    Task ResetPasswordAsync(string email, string resetCode, string newPassword);
}
