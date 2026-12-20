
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
        ValidateInformation(name, price, categoryId);

        if (stock < 0)
        {
            BusinessException.Throw(
                611201531,
                "Product stock cannot be negative.",
                BusinessErrorType.Validation);
        }

        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Stock = stock;
        CategoryId = categoryId;
    }

    public void UpdateInformation(
        string name,
        decimal price,
        Guid categoryId)
    {
        ValidateInformation(name, price, categoryId);

        Name = name;
        Price = price;
        CategoryId = categoryId;
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            BusinessException.Throw(
                611201550,
                "Quantity must be greater than zero.",
                BusinessErrorType.Validation);
        }

        Stock = checked(Stock + quantity);
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            BusinessException.Throw(
                611201552,
                "Quantity must be greater than zero.",
                BusinessErrorType.Validation);
        }

        if (Stock < quantity)
        {
            BusinessException.Throw(
                611201555,
                "Insufficient product stock.",
                BusinessErrorType.Validation);
        }

        Stock -= quantity;
    }

    private static void ValidateInformation(
        string name,
        decimal price,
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

        if (categoryId == Guid.Empty)
        {
            BusinessException.Throw(
                611241212,
                "Product category is required.",
                BusinessErrorType.Validation);
        }
    }
}
