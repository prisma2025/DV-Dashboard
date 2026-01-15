using System.ComponentModel.DataAnnotations;

namespace DvDashboard.Api.DTOs.Auth.Register;
public class RegisterRequestDto
{
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
    [Required]
    public string PasswordRepeat { get; set; }

}
