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

        var repoMock = new Mock<IGenericRepository<Product>>();

        repoMock.Setup(x => x.GetById(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var uowMock = new Mock<IUnitOfWork>();

        var handler = new IncreaseStockCommandHandler(
            repoMock.Object,
            uowMock.Object);

        var command = new IncreaseStockCommand(product.Id, 5);

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        product.Stock.Should().Be(15);
        result.Data.Should().BeTrue();

        uowMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
