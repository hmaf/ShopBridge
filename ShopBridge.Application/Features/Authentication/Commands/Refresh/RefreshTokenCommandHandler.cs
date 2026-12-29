
using MediatR;
using ShopBridge.Application.Abstractions.Identity;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Authentication.Commands.Login;

namespace ShopBridge.Application.Features.Authentication.Commands.Refresh;

public class RefreshTokenCommandHandler(
    IIdentityService identityService)
    : IRequestHandler<RefreshTokenCommand, ApiResponse<LoginResponse>>
{
    public async Task<ApiResponse<LoginResponse>> Handle(
        RefreshTokenCommand request, 
        CancellationToken cancellationToken)
    {
        var response = await identityService.RefreshAsync(
            request.refreshToken,
            cancellationToken);

        return ApiResponse<LoginResponse>.SuccessResponse(response);
    }
}
