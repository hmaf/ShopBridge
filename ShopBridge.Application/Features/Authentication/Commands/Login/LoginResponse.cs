
namespace ShopBridge.Application.Features.Authentication.Commands.Login;

public class LoginResponse
{
    public Guid UserId { get; set; }
    public string AccessToken { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public string RefreshToken { get; set; } = null!;
    public DateTime RefreshTokenExpiresAt { get; set; }
}
