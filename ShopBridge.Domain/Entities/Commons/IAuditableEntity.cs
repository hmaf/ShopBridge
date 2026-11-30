namespace ShopBridge.Domain.Entities.Commons;

public interface IAuditableEntity
{
    DateTime CDate { get; }
    Guid? CreatedBy { get; }

    DateTime? UDate { get; }
    Guid? UpdatedBy { get; }

    DateTime? DDate { get; }
    Guid? DeletedBy { get; }

    void SetCreated(DateTime date, Guid? userId);
    void SetUpdated(DateTime date, Guid? userId);
    void SetDeleted(DateTime date, Guid? userId);
}
