
using MediatR;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Authentication.Commands.Login;

namespace ShopBridge.Application.Features.Authentication.Commands.Refresh;

public record RefreshTokenCommand(string refreshToken)
    : IRequest<ApiResponse<LoginResponse>>;
