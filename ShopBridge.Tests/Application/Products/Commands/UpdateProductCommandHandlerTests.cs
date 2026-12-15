using FluentAssertions;
using Moq;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Features.Products.Commands.UpdateProduct;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;
using System.Linq.Expressions;

namespace ShopBridge.Tests.Application.Products.Commands;

public class UpdateProductCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Update_Product_And_Save_Changes()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var newCategoryId = Guid.NewGuid();

        var product = new Product(
            "Laptop",
            1000,
            5,
            categoryId);

        var productRepo = new Mock<IGenericRepository<Product>>();
        var categoryRepo = new Mock<IGenericRepository<Category>>();
        var uow = new Mock<IUnitOfWork>();

        var command = new UpdateProductCommand(
            product.Id,
            "Gaming Laptop",
            2000,
            10,
            newCategoryId);

        productRepo
            .Setup(x => x.GetById(
                command.id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        categoryRepo
            .Setup(x => x.Any(
                It.IsAny<Expression<Func<Category, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new UpdateProductCommandHandler(
            productRepo.Object,
            categoryRepo.Object,
            uow.Object);

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        result.Data.Should().Be(product.Id);

        product.Name.Should().Be("Gaming Laptop");
        product.Price.Should().Be(2000);
        product.Stock.Should().Be(10);
        product.CategoryId.Should().Be(newCategoryId);

        categoryRepo.Verify(
            x => x.Any(
                It.IsAny<Expression<Func<Category, bool>>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        uow.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_BusinessException_When_Product_NotFound()
    {
        // Arrange
        var productRepo = new Mock<IGenericRepository<Product>>();
        var categoryRepo = new Mock<IGenericRepository<Category>>();
        var uow = new Mock<IUnitOfWork>();

        var command = new UpdateProductCommand(
            Guid.NewGuid(),
            "Laptop",
            1000,
            10,
            Guid.NewGuid());

        productRepo
            .Setup(x => x.GetById(
                command.id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var handler = new UpdateProductCommandHandler(
            productRepo.Object,
            categoryRepo.Object,
            uow.Object);

        // Act
        var act = () => handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>();

        categoryRepo.Verify(
            x => x.Any(
                It.IsAny<Expression<Func<Category, bool>>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        uow.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}