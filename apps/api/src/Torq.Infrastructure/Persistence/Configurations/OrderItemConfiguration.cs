using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Torq.Domain.Entities;

namespace Torq.Infrastructure.Persistence.Configurations;

internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> b)
    {
        b.ToTable("order_items", t => t.HasCheckConstraint("ck_order_items_qty_positive", "quantity > 0"));
        b.HasKey(x => x.Id);
        b.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
        b.Property(x => x.ProductSku).HasMaxLength(64).IsRequired();
        b.Property(x => x.ProductName).HasMaxLength(200).IsRequired();
        b.Property(x => x.UnitPrice).HasColumnType("numeric(18,2)").IsRequired();
        b.Property(x => x.LineTotal).HasColumnType("numeric(18,2)").IsRequired();
    }
}
