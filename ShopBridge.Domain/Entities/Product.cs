
using ShopBridge.Domain.Entities.Commons;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Domain.Entities;

public class Product : BaseEntity<Guid>
{
    public string Name { get; private set; } = null!;

    public decimal Price { get; private set; }

    public int Stock { get; private set; }

    public Guid CategoryId { get; private set; }

    public Category Category { get; private set; } = null!;

    private Product()
    {
    }

    public Product(
        string name,
        decimal price,
        int stock,
        Guid categoryId)
    {
        ValidateInformation(name, price, stock, categoryId);

        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Stock = stock;
        CategoryId = categoryId;
    }

    public void UpdateInformation(
        string name,
        decimal price,
        int stock,
        Guid categoryId)
    {
        ValidateInformation(name, price, stock, categoryId);

        Name = name;
        Price = price;
        Stock = stock;
        CategoryId = categoryId;
    }

    private static void ValidateInformation(
        string name,
        decimal price,
        int stock,
        Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(name)
            || name.Length < 2
            || name.Length > 200)
        {
            BusinessException.Throw(
                611241205,
                "Product name must be between 2 and 200 characters.",
                BusinessErrorType.Validation);
        }

        if (price <= 0)
        {
            BusinessException.Throw(
                611241208,
                "Product price must be greater than zero.",
                BusinessErrorType.Validation);
        }

        if (stock < 0)
        {
            BusinessException.Throw(
                611241210,
                "Product stock cannot be negative.",
                BusinessErrorType.Validation);
        }

        if (categoryId == Guid.Empty)
        {
            BusinessException.Throw(
                611241212,
                "Product category is required.",
                BusinessErrorType.Validation);
        }
    }
}
