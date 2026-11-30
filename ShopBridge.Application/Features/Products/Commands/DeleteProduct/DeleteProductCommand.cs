using MediatR;
using ShopBridge.Application.Common.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopBridge.Application.Features.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(
        Guid Id)
        : IRequest<ApiResponse<bool>>
    {
    }
}
