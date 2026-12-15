
using FluentAssertions;
using Moq;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Features.Products.Queries.GetProductById;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Tests.Application.Products.Queries;

public class GetProductByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Product_When_Product_Exists()
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        var product = new Product(
            "Laptop",
            50000m,
            10,
            categoryId);

        var repositoryMock = new Mock<IGenericRepository<Product>>();

        repositoryMock
            .Setup(o => o.GetById(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var handler = new GetProductByIdQueryHandler(
            repositoryMock.Object);

        // Act
        var result = await handler.Handle(
            new GetProductByIdQuery(product.Id),
            CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Data!.Id.Should().Be(product.Id);
        result.Data.Name.Should().Be(product.Name);
        result.Data.Price.Should().Be(product.Price);
        result.Data.Stock.Should().Be(product.Stock);
        result.Data.CategoryId.Should().Be(categoryId);

        repositoryMock.Verify(
            o => o.GetById(
                product.Id,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Return_Null_When_Product_Does_Not_Exist()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var repositoryMock = new Mock<IGenericRepository<Product>>();

        repositoryMock
            .Setup(o => o.GetById(
                productId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var handler = new GetProductByIdQueryHandler(
            repositoryMock.Object);

        // Act
        Func<Task> act = async () => await handler.Handle(
            new GetProductByIdQuery(productId),
            CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<BusinessException>();
    }

    [Fact]
    public async Task Handle_Should_Throw_NotFound_BusinessException_When_Product_Does_Not_Exist()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var repositoryMock = new Mock<IGenericRepository<Product>>();

        repositoryMock
            .Setup(o => o.GetById(
                productId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var handler = new GetProductByIdQueryHandler(
            repositoryMock.Object);

        // Act
        Func<Task> act = async () => await handler.Handle(
            new GetProductByIdQuery(productId),
            CancellationToken.None);

        // Assert
        var exception = await act.Should()
            .ThrowAsync<BusinessException>();

        exception.Which.ErrorCode.Should().Be(611071709);
        exception.Which.ErrorType.Should().Be(BusinessErrorType.NotFound);

        exception.Which.Message.Should()
            .Be($"Product with ID '{productId}' was not found.");

        repositoryMock.Verify(
            o => o.GetById(
                productId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
