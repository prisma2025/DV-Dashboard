namespace DvDashboard.Api.DTOs.Auth.ConfirmUser;

public class ConfirmUserRequestDto
{
    public string Email { get; set; }
    public string Token { get; set; }
    public string Password { get; set; }
    public string PasswordRepeat { get; set; }
}
