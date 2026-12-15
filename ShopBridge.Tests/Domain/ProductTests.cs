
using FluentAssertions;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void Create_Product_Should_Set_Properties()
    {
        // Arrange
        string name = "Laptop";
        decimal price = 350000000;
        int stock = 3;
        Guid categoryId = Guid.NewGuid();

        // Act
        var product = new Product(
            name,
            price,
            stock,
            categoryId);

        // Assert
        product.Id.Should().NotBeEmpty();
        product.Name.Should().Be(name);
        product.Price.Should().Be(price);
        product.Stock.Should().Be(stock);
        product.CategoryId.Should().Be(categoryId);
    }

    [Fact]
    public void Create_Product_With_Empty_CategoryId_Should_ThrowBusinessException()
    {
        // Arrange
        var categoryId = Guid.Empty;

        // Act
        var act = () => new Product(
            "Laptop",
            1000,
            2,
            categoryId);

        // Assert
        act.Should().Throw<BusinessException>();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-10, 10)]
    [InlineData(10, -10)]
    public void Create_WithInvalidPriceOrStock_ThrowsBusinessException(
        decimal price,
        int stock)
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        // Act
        var act = () => new Product(
            "Laptop",
            price,
            stock,
            categoryId);

        // Assert
        act.Should().Throw<BusinessException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Update_WithInvalidName_ThrowsBusinessException(string name)
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        var product = new Product(
            "Laptop",
            1000,
            2,
            categoryId);

        // Act
        var act = () => product.UpdateInformation(
            name,
            1000,
            2,
            categoryId);

        // Assert
        act.Should().Throw<BusinessException>();
    }

    [Fact]
    public void Update_WithInvalidInformation_KeepsOriginalValues()
    {
        // Arrange
        var originalCategoryId = Guid.NewGuid();
        var newCategoryId = Guid.NewGuid();

        var product = new Product(
            "Laptop",
            1000,
            2,
            originalCategoryId);

        // Act
        var act = () => product.UpdateInformation(
            "",
            2000,
            5,
            newCategoryId);

        // Assert
        act.Should().Throw<BusinessException>();

        product.Name.Should().Be("Laptop");
        product.Price.Should().Be(1000);
        product.Stock.Should().Be(2);
        product.CategoryId.Should().Be(originalCategoryId);
    }

    [Fact]
    public void Update_WithValidInformation_Should_Update_CategoryId()
    {
        // Arrange
        var originalCategoryId = Guid.NewGuid();
        var newCategoryId = Guid.NewGuid();

        var product = new Product(
            "Laptop",
            1000,
            2,
            originalCategoryId);

        // Act
        product.UpdateInformation(
            "Gaming Laptop",
            2000,
            5,
            newCategoryId);

        // Assert
        product.Name.Should().Be("Gaming Laptop");
        product.Price.Should().Be(2000);
        product.Stock.Should().Be(5);
        product.CategoryId.Should().Be(newCategoryId);
    }

    [Fact]
    public void Update_WithEmptyCategoryId_Should_ThrowBusinessException()
    {
        // Arrange
        var originalCategoryId = Guid.NewGuid();

        var product = new Product(
            "Laptop",
            1000,
            2,
            originalCategoryId);

        // Act
        var act = () => product.UpdateInformation(
            "Gaming Laptop",
            2000,
            5,
            Guid.Empty);

        // Assert
        act.Should().Throw<BusinessException>();

        product.Name.Should().Be("Laptop");
        product.Price.Should().Be(1000);
        product.Stock.Should().Be(2);
        product.CategoryId.Should().Be(originalCategoryId);
    }
}
