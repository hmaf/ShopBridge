
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Entities.Commons;
using ShopBridge.Infra.Identity;
using ShopBridge.Infra.Persistence.Configurations;
using System.Linq.Expressions;

namespace ShopBridge.Infra.Persistence;

public class AppDbContext 
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);

        BaseEntityConfiguration.Apply(modelBuilder);

        ApplySoftDeleteFilters(modelBuilder);
    }

    public override int SaveChanges(
        bool acceptAllChangesOnSuccess)
    {
        UpdateAuditFields();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();

        return base.SaveChangesAsync(
            acceptAllChangesOnSuccess,
            cancellationToken);
    }

    private void UpdateAuditFields()
    {
        var entries = ChangeTracker
            .Entries<IAuditableEntity>()
            .Where(entry =>
                entry.State is EntityState.Added
                    or EntityState.Modified
                    or EntityState.Deleted)
            .ToList();

        var currentTime = DateTime.Now;

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.SetCreated(currentTime, null);
                    break;

                case EntityState.Modified:
                    entry.Entity.SetUpdated(currentTime, null);
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.SetDeleted(currentTime, null);
                    break;
            }
        }
    }

    private static void ApplySoftDeleteFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (IsBaseEntity(entityType.ClrType) ||
                entityType.ClrType == typeof(ApplicationUser))
            {
                ApplySoftDeleteFilter(
                    modelBuilder,
                    entityType.ClrType);
            }
        }
    }

    private static bool IsBaseEntity(Type type)
    {
        while (type is not null)
        {
            if (type.IsGenericType &&
                type.GetGenericTypeDefinition() == typeof(BaseEntity<>))
            {
                return true;
            }

            type = type.BaseType!;
        }

        return false;
    }

    private static void ApplySoftDeleteFilter(
        ModelBuilder modelBuilder,
        Type entityType)
    {
        var parameter = Expression.Parameter(entityType, "entity");

        var deletedDate = Expression.Property(
            parameter,
            nameof(BaseEntity<Guid>.DDate));

        var filter = Expression.Lambda(
            Expression.Equal(
                deletedDate,
                Expression.Constant(null, typeof(DateTime?))),
            parameter);

        modelBuilder.Entity(entityType)
            .HasQueryFilter(filter);
    }
}
