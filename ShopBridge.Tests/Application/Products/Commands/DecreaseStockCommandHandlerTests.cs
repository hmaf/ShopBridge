
using FluentAssertions;
using Moq;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Features.Products.Commands.DecreaseStock;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;
using System.Linq.Expressions;

namespace ShopBridge.Tests.Application.Products.Commands;

public class DecreaseStockCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Decrease_Product_Stock()
    {
        // Arrange
        var product = new Product(
            "Laptop",
            1500m,
            10,
            Guid.NewGuid());

        var quantity = 4;

        var repoMock = new Mock<IProductRepository>();

        repoMock
            .Setup(x => x.GetById(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        repoMock
            .Setup(x => x.DecreaseStockAsync(
                product.Id,
                quantity,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new DecreaseStockCommandHandler(
            repoMock.Object);

        var command = new DecreaseStockCommand(
            product.Id,
            quantity);

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        result.Data.Should().BeTrue();

        repoMock.Verify(
            x => x.GetById(
                product.Id,
                It.IsAny<CancellationToken>()),
            Times.Once);

        repoMock.Verify(
            x => x.DecreaseStockAsync(
                product.Id,
                quantity,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Stock_Is_Insufficient()
    {
        // Arrange
        var product = new Product(
            "Laptop",
            1500m,
            5,
            Guid.NewGuid());

        var repoMock = new Mock<IProductRepository>();

        repoMock.Setup(x => x.GetById(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var handler = new DecreaseStockCommandHandler(
            repoMock.Object);

        var command = new DecreaseStockCommand(product.Id, 10);

        // Act
        var act = async () => await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>();

        product.Stock.Should().Be(5);
    }
}
