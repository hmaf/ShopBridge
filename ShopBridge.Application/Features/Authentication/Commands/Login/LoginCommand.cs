
using MediatR;
using ShopBridge.Application.Common.Mapping;

namespace ShopBridge.Application.Features.Authentication.Commands.Login;

public record LoginCommand(
    string email,
    string password)
    : IRequest<ApiResponse<LoginResponse>>;
