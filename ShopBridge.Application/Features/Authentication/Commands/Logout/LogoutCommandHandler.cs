
using MediatR;
using ShopBridge.Application.Abstractions.Identity;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Authentication.Commands.Login;

namespace ShopBridge.Application.Features.Authentication.Commands.Logout;

public class LogoutCommandHandler(
    IIdentityService identityService)
    : IRequestHandler<LogoutCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(
        LogoutCommand request, 
        CancellationToken cancellationToken)
    {
        await identityService.RevokeRefreshTokenAsync(
            request.refreshToken,
            cancellationToken);

        return ApiResponse<bool>.SuccessResponse(true);
    }
}
