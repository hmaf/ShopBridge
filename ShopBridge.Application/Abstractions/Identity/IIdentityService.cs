using ShopBridge.Application.Features.Authentication.Commands.Login;
using ShopBridge.Application.Features.Authentication.Commands.Register;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopBridge.Application.Abstractions.Identity
{
    public interface IIdentityService
    {
        Task<Guid> RegisterAsync(
            RegisterCommand request,
            CancellationToken cancellationToken);

        Task<LoginResponse> LoginAsync(
            LoginCommand request, 
            CancellationToken cancellationToken);

        Task<LoginResponse> RefreshAsync(
            string refreshToken,
            CancellationToken cancellationToken);

        Task RevokeRefreshTokenAsync(
            string refreshToken,
            CancellationToken cancellationToken);
    }
}
