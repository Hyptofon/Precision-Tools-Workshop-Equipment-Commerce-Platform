using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Torq.Domain.Entities;

namespace Torq.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("products", t =>
        {
            t.HasCheckConstraint("ck_products_price_positive", "price > 0");
            t.HasCheckConstraint("ck_products_stock_non_negative", "stock_quantity >= 0");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id");
        b.Property(x => x.Sku).HasColumnName("sku").HasMaxLength(64).IsRequired();
        b.HasIndex(x => x.Sku).IsUnique();
        b.Property(x => x.Slug).HasColumnName("slug").HasMaxLength(180).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        b.Property(x => x.ShortDescription).HasColumnName("short_description").HasMaxLength(500).IsRequired();
        b.Property(x => x.Description).HasColumnName("description").IsRequired();
        b.Property(x => x.Price).HasColumnName("price").HasColumnType("numeric(18,2)").IsRequired();
        b.Property(x => x.StockQuantity).HasColumnName("stock_quantity").IsRequired();
        b.Property(x => x.CategoryId).HasColumnName("category_id");
        b.Property(x => x.BrandId).HasColumnName("brand_id");
        b.Property(x => x.ImageUrl).HasColumnName("image_url").HasMaxLength(500).IsRequired();
        b.Property(x => x.ImageAlt).HasColumnName("image_alt").HasMaxLength(255).IsRequired();
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        b.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken().HasDefaultValue(1L);

        b.HasIndex(x => new { x.IsActive, x.CategoryId, x.Price });
        b.HasIndex(x => new { x.IsActive, x.BrandId, x.Price });

        b.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Brand).WithMany().HasForeignKey(x => x.BrandId).OnDelete(DeleteBehavior.Restrict);
    }
}
