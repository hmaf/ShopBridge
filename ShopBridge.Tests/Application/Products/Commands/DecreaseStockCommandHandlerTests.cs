
using FluentAssertions;
using Moq;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Features.Products.Commands.DecreaseStock;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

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

        var repoMock = new Mock<IGenericRepository<Product>>();

        repoMock.Setup(x => x.GetById(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var uowMock = new Mock<IUnitOfWork>();

        var handler = new DecreaseStockCommandHandler(
            repoMock.Object,
            uowMock.Object);

        var command = new DecreaseStockCommand(product.Id, 4);

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        product.Stock.Should().Be(6);
        result.Data.Should().BeTrue();

        uowMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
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

        var repoMock = new Mock<IGenericRepository<Product>>();

        repoMock.Setup(x => x.GetById(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var uowMock = new Mock<IUnitOfWork>();

        var handler = new DecreaseStockCommandHandler(
            repoMock.Object,
            uowMock.Object);

        var command = new DecreaseStockCommand(product.Id, 10);

        // Act
        var act = async () => await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>();

        product.Stock.Should().Be(5);

        uowMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
