using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.Services.Interfaces;
using DvDashboard.Database.Entities;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DvDashboard.Api.Services;

public class UsersService : IUsersService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IEmailService emailService;
    private readonly RoleManager<ApplicationRole> roleManager;
    private readonly ICookingGroupRepository cookingGroupRepo;
    private readonly string frontendUrl;

    public UsersService(UserManager<ApplicationUser> userManager,IEmailService emailService,RoleManager<ApplicationRole> roleManager,ICookingGroupRepository cookingGroupRepo, IConfiguration configuration)
    {
        this.userManager = userManager;
        this.emailService = emailService;
        this.roleManager = roleManager;
        this.cookingGroupRepo = cookingGroupRepo;
        frontendUrl = configuration.GetValue<string>("FrontendUrl") ?? "";
    }

    public async Task AddAsync(ApplicationUser user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User object cannot be null.");
        }

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new ArgumentException("User email is required.", nameof(user.Email));
        }

        var alreadyRegistered = await userManager.FindByEmailAsync(user.Email);
        if (alreadyRegistered != null)
        {
            throw new InvalidOperationException($"A user with email {user.Email} is already registered.");
        }

        var result = await userManager.CreateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        await SendInvitationMailAsync(user);
    }

    private async Task SendInvitationMailAsync(ApplicationUser user)
    {
        if (user == null || string.IsNullOrWhiteSpace(user.Email))
        {
            throw new ArgumentException("Valid user and email are required to send an invitation email.", nameof(user));
        }

        var confirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        if (string.IsNullOrWhiteSpace(confirmationToken))
        {
            throw new InvalidOperationException("Failed to generate confirmation token for the user.");
        }

        var encodedToken = Uri.EscapeDataString(confirmationToken);

        var subject = "Zugang zu den PRISMA-Anmeldungsdaten";
        var body = $@"<p>Hallo {user.Name},</p>
                <p>als Verantwortlicher für eine Kochgruppe bei PRISMA hast du nun Zugriff auf unser Online-Dashboard. Dort kannst du die Anmeldungen der Teilnehmenden einsehen.</p>
                <p>Um dein Konto zu aktivieren, klicke bitte auf den folgenden Button:</p>
                <p style='text-align: center;'>
                    <a href='{frontendUrl}/confirm-email?email={Uri.EscapeDataString(user.Email)}&token={encodedToken}' 
                       style='display: inline-block; padding: 10px 20px; font-size: 16px; font-weight: bold; color: white; background-color: #007BFF; border-radius: 5px; text-decoration: none;'>
                        Zum Dashboard
                    </a>
                </p>
                <p>Solltest du Fragen haben oder auf Probleme stoßen, melde dich bitte bei uns unter <a href='mailto:anmeldung@prisma2025.de'>anmeldung@prisma2025.de</a>.</p>
                <p>Viele Grüße und Gut Pfad,<br>das Prisma-Team</p>";

        try
        {
            await emailService.SendEmailAsync(user.Email, subject, body);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to send an email to {user.Email}.", ex);
        }
    }

    public async Task AddToRolesAsync(Guid userId, List<Guid>? roleIds, Guid? cookingGroupId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("Invalid user ID.", nameof(userId));
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {userId} not found.");
        }

        CookingGroup? cookingGroup = null;
        if (cookingGroupId != null && cookingGroupId != Guid.Empty)
        {
            cookingGroup = cookingGroupRepo.GetById(cookingGroupId.Value);
            if (cookingGroup == null)
            {
                throw new InvalidOperationException($"Cooking group with ID {cookingGroupId} not found.");
            }
        }

        var currentRoles = await userManager.GetRolesAsync(user);

        if (roleIds == null || !roleIds.Any())
        {
            var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to remove all roles from user: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
            }

            user.CookingGroup = null;

            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to update user: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");
            }
            return;
        }

        foreach (var currentRoleName in currentRoles)
        {
            if (!roleIds.Any(roleId => roleId.ToString() == currentRoleName))
            {
                var removeResult = await userManager.RemoveFromRoleAsync(user, currentRoleName);
                if (!removeResult.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to remove user from role {currentRoleName}: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
                }
            }
        }

        bool isInDioezesanverantwortlicheRole = false;

        foreach (var roleId in roleIds)
        {
            var role = await roleManager.FindByIdAsync(roleId.ToString());
            if (role == null)
            {
                throw new InvalidOperationException($"Role with ID {roleId} not found.");
            }

            var isInRole = await userManager.IsInRoleAsync(user, role.Name);
            if (!isInRole)
            {
                var result = await userManager.AddToRoleAsync(user, role.Name);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to add user to role {role.Name}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }

            if (role.Name == UserRoles.Dioezesanverantwortliche)
            {
                isInDioezesanverantwortlicheRole = true;
                user.CookingGroup = cookingGroup;
            }
        }

        if (!isInDioezesanverantwortlicheRole)
        {
            user.CookingGroup = null;
        }

        var updateResultFinal = await userManager.UpdateAsync(user);
        if (!updateResultFinal.Succeeded)
        {
            throw new InvalidOperationException($"Failed to update user: {string.Join(", ", updateResultFinal.Errors.Select(e => e.Description))}");
        }
    }

    public async Task<List<ApplicationRole>> GetRolesForUserAsync(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("Invalid user ID.", nameof(userId));
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {userId} not found.");
        }

        var roleIds = await userManager.GetRolesAsync(user);
        List<ApplicationRole> allRoles = roleManager.Roles.ToList();

        var filteredRoles = allRoles.Where(role => roleIds.Contains(role.Name.ToString())).ToList();
        return filteredRoles;
    }

    public async Task DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Invalid user ID.", nameof(id));
        }

        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {id} not found.");
        }

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to delete user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }

    public List<ApplicationUser> GetAll()
    {
        return userManager.Users.Include(u => u.CookingGroup).ToList();
    }

    public async Task<ApplicationUser> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Invalid user ID.", nameof(id));
        }

        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {id} not found.");
        }

        return user;
    }

    public async Task UpdateAsync(ApplicationUser user)
    {
        if (user == null || user.Id == Guid.Empty)
        {
            throw new ArgumentException("Invalid user object.", nameof(user));
        }

        var existingUser = await userManager.FindByIdAsync(user.Id.ToString());
        if (existingUser == null)
        {
            throw new InvalidOperationException($"User with ID {user.Id} not found.");
        }

        existingUser.UserName = user.UserName ?? existingUser.UserName;
        existingUser.Name = user.Name ?? existingUser.Name;
        existingUser.Email = user.Email ?? existingUser.Email;

        var result = await userManager.UpdateAsync(existingUser);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to update user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }

    public async Task ResendConfirmationLink(Guid id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());

        if(user == null)
        {
            throw new ArgumentNullException();
        }

        await SendInvitationMailAsync(user);
    }

    public async Task SendForgotPasswordLinkAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null) 
        {
            return;
        }

        await SendPasswordResetMailAsync(user);
    }

    public async Task ResetPasswordAsync(string email, string resetCode, string newPassword)
    {
        var user = await userManager.FindByEmailAsync(email);

        if(user == null)
        {
            throw new ArgumentNullException();
        }

        await userManager.ResetPasswordAsync(user, resetCode, newPassword);
    }

    private async Task SendPasswordResetMailAsync(ApplicationUser user)
    {
        if (user == null || string.IsNullOrWhiteSpace(user.Email))
        {
            throw new ArgumentException("Valid user and email are required to send an invitation email.", nameof(user));
        }

        var pwdResetToken = await userManager.GeneratePasswordResetTokenAsync(user);

        if (string.IsNullOrWhiteSpace(pwdResetToken))
        {
            throw new InvalidOperationException("Failed to generate confirmation token for the user.");
        }

        var encodedToken = Uri.EscapeDataString(pwdResetToken);

        var subject = "[PRISMA DV-Dashboard] Passwort zurücksetzen";
        var body = $@"<p>Hallo {user.Name},</p>
                <p>du hast eine Anfrage zum Zurücksetzen deines Passworts gestellt. Klicke bitte auf den folgenden Button, um ein neues Passwort zu setzen:</p>
                <p style='text-align: center;'>
                    <a href='{frontendUrl}/reset-password?email={Uri.EscapeDataString(user.Email)}&token={encodedToken}' 
                       style='display: inline-block; padding: 10px 20px; font-size: 16px; font-weight: bold; color: white; background-color: #007BFF; border-radius: 5px; text-decoration: none;'>
                        Passwort zurücksetzen
                    </a>
                </p>
                <p>Falls du diese Anfrage nicht gestellt hast, kannst du diese E-Mail ignorieren. Dein Passwort bleibt unverändert.</p>
                <p>Bei Fragen oder Problemen wende dich bitte an <a href='mailto:anmeldung@prisma2025.de'>anmeldung@prisma2025.de</a>.</p>
                <p>Viele Grüße und Gut Pfad,<br>das Prisma-Team</p>";

        try
        {
            await emailService.SendEmailAsync(user.Email, subject, body);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to send an email to {user.Email}.", ex);
        }
    }
}
