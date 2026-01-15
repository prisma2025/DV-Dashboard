using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.Auth.ChangePassword;
using DvDashboard.Api.DTOs.Auth.Login;
using DvDashboard.Api.DTOs.Auth.RefreshToken;
using DvDashboard.Api.DTOs.Auth.Register;
using DvDashboard.Api.Services;
using DvDashboard.Database.Entities;
using DvDashboard.Database.Utils;
using DvDashboard.Api.DTOs.Auth.ConfirmUser;
using DvDashboard.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity.Data;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly SignInManager<ApplicationUser> signInManager;
    private readonly TokenGenerator tokenGenerator;
    private readonly IRefreshTokenRepository refreshTokenRepo;
    private readonly IPasswordValidator<ApplicationUser> passwordValidator;
    private readonly IUsersService usersService;

    public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, TokenGenerator tokenGenerator, IRefreshTokenRepository refreshTokenRepo, 
        IPasswordValidator<ApplicationUser> passwordValidator, IUsersService usersService)
    {
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.tokenGenerator = tokenGenerator;
        this.refreshTokenRepo = refreshTokenRepo;
        this.passwordValidator = passwordValidator;
        this.usersService = usersService;
    }

    [HttpPost("Login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
    {
        Microsoft.AspNetCore.Identity.SignInResult result = await signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);

        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        var user = await userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return NotFound();
        }

        var accessToken = await tokenGenerator.GenerateAccessTokenAsync(user);
        var refreshToken = tokenGenerator.GenerateRefreshToken();

        var newRefreshToken = new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };

        try
        {
            await refreshTokenRepo.AddAsync(newRefreshToken);

            LoginResponseDto response = new LoginResponseDto
            {
                Id = user.Id,
                Email = user.Email!,
                Token = accessToken,
                RefreshToken = refreshToken
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex);
        }
    }

    [HttpPost("Confirm")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] ConfirmUserRequestDto model)
    {
        if (!model.Password.Equals(model.PasswordRepeat))
        {
            return BadRequest("Password and PasswordRepeat must be equal!");
        }

        var user = await userManager.FindByEmailAsync(model.Email);

        if(user == null)
        {
            return BadRequest("The user doesn't exist");
        }

        var passwordValidationResult = await passwordValidator.ValidateAsync(userManager, user, model.Password);
        if(passwordValidationResult.Succeeded == false)
        {
            return BadRequest("Your Password is not strong enough. Please make sure to include at least 8 characters including uppercase letters, lowercase letters, digits and special characters");
        }

        var emailConfirmationResult = await userManager.ConfirmEmailAsync(user, model.Token);
        if(emailConfirmationResult.Succeeded == false)
        {
            return BadRequest("The Link you used may be older than 14 days and no longer valid");
        }

        var hashedPassword = userManager.PasswordHasher.HashPassword(user, model.Password);
        user.PasswordHash = hashedPassword;
        try
        {
            await userManager.UpdateAsync(user);
        }
        catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }

        return Ok();
    }

    [HttpPost("ChangePassword")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto model)
    {
        var user = await userManager.GetUserAsync(User);

        if (user == null)
        {
            throw new ArgumentNullException(nameof(user));
        }

        if (!model.NewPassword.Equals(model.NewPasswordRepeat))
        {
            return BadRequest("NewPassword and NewPasswordRepeat must match!");
        }

        var res = await userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
        if (!res.Succeeded)
        {
            return BadRequest(res.Errors);
        }

        try
        {
            await refreshTokenRepo.InvalidateTokensForUserIdAsync(user.Id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

        return Ok();
    }

    [HttpPost("RefreshToken")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto model)
    {
        var refreshToken = await refreshTokenRepo.GetByTokenAsync(model.RefreshToken);

        if (refreshToken == null || refreshToken.IsRevoked || refreshToken.ExpiryDate <= DateTime.UtcNow)
        {
            return BadRequest("Invalid refresh token.");
        }

        var user = await userManager.FindByIdAsync(refreshToken.UserId.ToString());
        if (user == null)
        {
            return Unauthorized();
        }

        refreshToken.IsRevoked = true;
        var newRefreshToken = tokenGenerator.GenerateRefreshToken();

        var newRefreshTokenEntity = new RefreshToken
        {
            Token = newRefreshToken,
            UserId = user.Id,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };

        try
        {
            await refreshTokenRepo.AddAsync(newRefreshTokenEntity);

            var accessToken = await tokenGenerator.GenerateAccessTokenAsync(user);

            var response = new RefreshTokenResponseDto
            {
                Token = accessToken,
                RefreshToken = newRefreshToken
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("Logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized("User not found.");
        }

        try
        {
            await refreshTokenRepo.InvalidateTokensForUserIdAsync(user.Id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

        return Ok();
    }

    [HttpPost("ForgotPassword")]
    [AllowAnonymous]
    public async Task<ActionResult> ForgotPasswordAsync([FromBody] ForgotPasswordRequest request)
    {
        try
        {
            await usersService.SendForgotPasswordLinkAsync(request.Email);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("ResetPassword")]
    [AllowAnonymous]
    public async Task<ActionResult> ResetPasswordAsync([FromBody] ResetPasswordRequest request)
    {
        try
        {
            await usersService.ResetPasswordAsync(request.Email, request.ResetCode, request.NewPassword);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
