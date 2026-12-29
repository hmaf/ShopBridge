
using MediatR;
using ShopBridge.Application.Common.Mapping;

namespace ShopBridge.Application.Features.Authentication.Commands.Logout;

public record LogoutCommand(string refreshToken)
    : IRequest<ApiResponse<bool>>;
