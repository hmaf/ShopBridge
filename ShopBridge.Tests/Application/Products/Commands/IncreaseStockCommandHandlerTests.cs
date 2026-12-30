using FluentAssertions;
using Moq;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Features.Products.Commands.IncreaseStock;
using ShopBridge.Domain.Entities;

namespace ShopBridge.Tests.Application.Products.Commands;

public class IncreaseStockCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Increase_Product_Stock()
    {
        // Arrange
        var product = new Product(
            "Laptop",
            1500m,
            10,
            Guid.NewGuid());

        var quantity = 5;

        var repoMock = new Mock<IProductRepository>();

        repoMock.Setup(x => x.GetById(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        repoMock
            .Setup(o => o.IncreaseStockAsync(
                product.Id,
                quantity,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new IncreaseStockCommandHandler(repoMock.Object);

        var command = new IncreaseStockCommand(product.Id, quantity);

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        result.Data.Should().BeTrue();

        repoMock.Verify(o=>o.GetById(
            product.Id,
            It.IsAny<CancellationToken>()), Times.Once);

        repoMock.Verify(o => o.IncreaseStockAsync(
            product.Id,
            quantity,
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
