using ShopBridge.Domain.Entities.Commons;
using ShopBridge.Domain.Exceptions;
using System.Runtime.CompilerServices;

namespace ShopBridge.Domain.Entities;

public class Category
    : BaseEntity<Guid>
{
    public string Name { get; private set; } = null!;

    public Guid? ParentId { get; private set; }

    public Category? Parent { get; private set; }

    public ICollection<Category> Children { get; private set; }
        = new List<Category>();

    public Category()
    {

    }

    public Category(string name, Guid? parentId = null)
    {
        Id = Guid.NewGuid();

        ValidateInformation(name, parentId);

        Name = name;
        ParentId = parentId;
    }

    private void UpdateInformation(string name, Guid? parentId = null)
    {
        ValidateInformation(name, parentId);

        Name = name;
        ParentId = parentId;
    }

    private void ValidateInformation(string name, Guid? parentId = null)
    {
        if (string.IsNullOrWhiteSpace(name)
            || name.Length < 2
            || name.Length > 200)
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
