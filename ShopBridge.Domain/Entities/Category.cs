using ShopBridge.Domain.Entities.Commons;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Domain.Entities;

public class Category : BaseEntity<Guid>
{
    public string Name { get; private set; } = null!;

    public Guid? ParentId { get; private set; }

    public Category? Parent { get; private set; }

    public ICollection<Category> Children { get; private set; }
        = new List<Category>();

    public ICollection<Product> Products { get; private set; }
        = new List<Product>();

    public Category()
    {
        
    }

    public Category(string name, Guid? parentId = null)
    {
        Id = Guid.NewGuid();

        ValidateInformation(name, parentId);

        Name = name.Trim();
        ParentId = parentId;
    }

    public void UpdateInformation(string name, Guid? parentId = null)
    {
        ValidateInformation(name, parentId);

        Name = name.Trim();
        ParentId = parentId;
    }

    private void ValidateInformation(string name, Guid? parentId)
    {
        if (string.IsNullOrWhiteSpace(name)
            || name.Trim().Length < 2
            || name.Trim().Length > 200)
        {
            BusinessException.Throw(
                612011619,
                "Category name must be between 2 and 200 characters.",
                BusinessErrorType.Validation);
        }

        if (parentId.HasValue && parentId.Value == Id)
        {
            BusinessException.Throw(
                612011622,
                "A category cannot be its own parent.",
                BusinessErrorType.Validation);
        }
    }
}
