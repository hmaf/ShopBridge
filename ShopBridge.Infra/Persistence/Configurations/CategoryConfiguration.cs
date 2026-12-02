using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopBridge.Domain.Entities;

namespace ShopBridge.Infra.Persistence.Configurations;

public class CategoryConfiguration
    : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasOne(o => o.Parent)
            .WithMany(o => o.Children)
            .HasForeignKey(o => o.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.ParentId);

        builder.Property<string>("NormalizedName")
            .HasComputedColumnSql(
                "lower(\"Name\")",
                stored: true);

        builder.HasIndex("NormalizedName")
            .IsUnique()
            .HasFilter("\"ParentId\" IS NULL AND \"DDate\" IS NULL")
            .HasDatabaseName("IX_Categories_Root_Name");

        builder.HasIndex("ParentId", "NormalizedName")
            .IsUnique()
            .HasFilter("\"ParentId\" IS NOT NULL AND \"DDate\" IS NULL")
            .HasDatabaseName("IX_Categories_Parent_Name");
    }
}
