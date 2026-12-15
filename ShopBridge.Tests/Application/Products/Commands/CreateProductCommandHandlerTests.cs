using FluentAssertions;
using Moq;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Features.Products.Commands.CreateProduct;
using ShopBridge.Domain.Entities;
using System.Linq.Expressions;

namespace ShopBridge.Tests.Application.Products.Commands;

public class CreateProductCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Create_Product_And_Save_Changes()
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        var productRepository = new Mock<IGenericRepository<Product>>();
        var categoryRepository = new Mock<IGenericRepository<Category>>();
        var unitOfWork = new Mock<IUnitOfWork>();

        var command = new CreateProductCommand(
            "PC",
            1500,
            5,
            categoryId);

        categoryRepository
            .Setup(x => x.Any(
                It.IsAny<Expression<Func<Category, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new CreateProductCommandHandler(
            categoryRepository.Object,
            productRepository.Object,
            unitOfWork.Object);

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        result.Data.Should().NotBeEmpty();

        productRepository.Verify(x =>
            x.Add(
                It.Is<Product>(p =>
                    p.Name == "PC"
                    && p.Price == 1500
                    && p.Stock == 5
                    && p.CategoryId == categoryId),
                It.IsAny<CancellationToken>()),
            Times.Once);

        categoryRepository.Verify(x =>
            x.Any(
                It.IsAny<Expression<Func<Category, bool>>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}