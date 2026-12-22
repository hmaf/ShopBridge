
using MediatR;
using ShopBridge.Application.Common.Mapping;

namespace ShopBridge.Application.Features.Authentication.Commands.Register;

public class RegisterCommand : IRequest<ApiResponse<Guid>>
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
