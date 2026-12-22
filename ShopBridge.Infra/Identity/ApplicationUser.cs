
using Microsoft.AspNetCore.Identity;
using ShopBridge.Domain.Entities.Commons;

namespace ShopBridge.Infra.Identity;

public class ApplicationUser : IdentityUser<Guid>, IAuditableEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime CDate { get; private set; }
    public Guid? CreatedBy { get; private set; }
    public DateTime? UDate { get; private set; }
    public Guid? UpdatedBy { get; private set; }
    public DateTime? DDate { get; private set; }
    public Guid? DeletedBy { get; private set; }


    public void SetCreated(DateTime date, Guid? userId)
    {
        CDate = date;
        CreatedBy = userId;
    }

    public void SetUpdated(DateTime date, Guid? userId)
    {
        UDate = date;
        UpdatedBy = userId;
    }

    public void SetDeleted(DateTime date, Guid? userId)
    {
        DDate = date;
        DeletedBy = userId;
    }
}
