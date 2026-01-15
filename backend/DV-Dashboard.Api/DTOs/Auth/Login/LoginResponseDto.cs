namespace DvDashboard.Api.DTOs.Auth.Login;

public class LoginResponseDto
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string Token { get; set; }
    public string RefreshToken { get; set; }
}