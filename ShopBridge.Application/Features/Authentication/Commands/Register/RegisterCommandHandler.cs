
using Mapster;
using MediatR;
using ShopBridge.Application.Abstractions.Identity;
using ShopBridge.Application.Common.Mapping;

namespace ShopBridge.Application.Features.Authentication.Commands.Register;

public class RegisterCommandHandler(
    IIdentityService identityService)
    : IRequestHandler<RegisterCommand, ApiResponse<Guid>>
{
    public async Task<ApiResponse<Guid>> Handle(
        RegisterCommand request, 
        CancellationToken cancellationToken)
    {
        var userId = await identityService.RegisterAsync(
            request,
            cancellationToken);

        return ApiResponse<Guid>.SuccessResponse(userId);
    }
}
