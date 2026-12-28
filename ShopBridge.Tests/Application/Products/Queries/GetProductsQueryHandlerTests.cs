using FluentAssertions;
using Moq;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Pagination;
using ShopBridge.Application.Features.Products.Queries.GetProducts;
using ShopBridge.Domain.Entities;

namespace ShopBridge.Tests.Application.Products.Queries;

public class GetProductsQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Products_From_Repository()
    {
        // Arrange
        var products = new List<Product>
        {
            new("Laptop", 50000m, 10, Guid.NewGuid()),
            new("Mouse", 1000m, 20, Guid.NewGuid())
        };

        var repositoryMock = new Mock<IProductRepository>();

        repositoryMock
            .Setup(x => x.GetPaged(
                It.IsAny<IQueryable<Product>>(),
                It.IsAny<PaginationRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaginationResponse<Product>
            {
                Items = products,
                PageNumber = 1,
                PageSize = 10,
                TotalCount = 2
            });

        var handler = new GetProductsQueryHandler(repositoryMock.Object);

        // Act
        var result = await handler.Handle(
            new GetProductsQuery(
                pageNumber: 1,
                pageSize: 10),
            CancellationToken.None);

        // Assert
        var data = result.Data
            ?? throw new InvalidOperationException(
                "Handler response data should not be null.");

        result.Data.TotalCount.Should().Be(2);

        repositoryMock.Verify(
            x => x.GetAllQuery(),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Return_Empty_List_When_No_Products_Exist()
    {
        // Arrange
        var repositoryMock = new Mock<IProductRepository>();

        repositoryMock
        .Setup(x => x.GetAllQuery())
        .Returns(new List<Product>().AsQueryable());

        repositoryMock
            .Setup(x => x.GetPaged(
                It.IsAny<IQueryable<Product>>(),
                It.IsAny<PaginationRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaginationResponse<Product>
            {
                Items = [],
                PageNumber = 1,
                PageSize = 10,
                TotalCount = 0
            });

        var handler = new GetProductsQueryHandler(repositoryMock.Object);

        // Act
        var result = await handler.Handle(
            new GetProductsQuery(
                pageNumber: 1,
                pageSize: 10),
            CancellationToken.None);

        // Assert
        result.Data.Should().NotBeNull();
        result.Data.Items.Should().BeEmpty();
        result.Data.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Handle_Should_Pass_CancellationToken_To_Repository()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        var expectedToken = cts.Token;

        var repositoryMock = new Mock<IProductRepository>();

        repositoryMock
            .Setup(x => x.GetAll(expectedToken))
            .ReturnsAsync(new List<Product>());

        var handler = new GetProductsQueryHandler(repositoryMock.Object);

        // Act
        await handler.Handle(
            new GetProductsQuery(pageNumber: 1, pageSize: 10),
            expectedToken);

        // Assert
        repositoryMock.Verify(
            x => x.GetPaged(
                It.IsAny<IQueryable<Product>>(),
                It.IsAny<PaginationRequest>(),
                expectedToken),
            Times.Once);
    }
}