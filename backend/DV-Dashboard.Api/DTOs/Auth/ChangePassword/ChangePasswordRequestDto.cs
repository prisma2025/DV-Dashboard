using System.ComponentModel.DataAnnotations;

namespace DvDashboard.Api.DTOs.Auth.ChangePassword;

public class ChangePasswordRequestDto
{
    [Required]
    public string OldPassword { get; set; }
    [Required]
    public string NewPassword { get; set; }
    [Required]
    public string NewPasswordRepeat { get; set; }
}
