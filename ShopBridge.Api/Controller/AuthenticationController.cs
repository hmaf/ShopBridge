
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Authentication.Commands.Login;
using ShopBridge.Application.Features.Authentication.Commands.Logout;
using ShopBridge.Application.Features.Authentication.Commands.Refresh;
using ShopBridge.Application.Features.Authentication.Commands.Register;

namespace ShopBridge.Api.Controller;

[Route("api/Authentication")]
[ApiController]
public class AuthenticationController : BaseController
{
    public AuthenticationController(ISender sender) : base(sender)
    {
    }

    [HttpPost("register")]
    public async Task<ApiResponse<Guid>> Register(
        RegisterCommand command,
        CancellationToken cancellationToken)
        => await _sender.Send(command, cancellationToken);

    [HttpPost("login")]
    public async Task<ApiResponse<LoginResponse>> Login(
        LoginCommand command,
        CancellationToken cancellationToken)
        => await _sender.Send(command, cancellationToken);

    [HttpPost("refresh")]
    public async Task<ApiResponse<LoginResponse>> Refresh(
       RefreshTokenCommand command,
       CancellationToken cancellationToken)
       => await _sender.Send(command, cancellationToken);

    [HttpPost("logout")]
    public async Task<ApiResponse<bool>> Logout(
        LogoutCommand command,
        CancellationToken cancellationToken)
        => await _sender.Send(command, cancellationToken);
}
