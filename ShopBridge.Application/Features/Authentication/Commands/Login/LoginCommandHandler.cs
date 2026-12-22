
using MediatR;
using ShopBridge.Application.Abstractions.Identity;
using ShopBridge.Application.Common.Mapping;

namespace ShopBridge.Application.Features.Authentication.Commands.Login;

public class LoginCommandHandler(
    IIdentityService identityService)
    : IRequestHandler<LoginCommand, ApiResponse<LoginResponse>>
{
    public async Task<ApiResponse<LoginResponse>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var response = await identityService.LoginAsync(
            request,
            cancellationToken);

        return ApiResponse<LoginResponse>.SuccessResponse(response);
    }
}
