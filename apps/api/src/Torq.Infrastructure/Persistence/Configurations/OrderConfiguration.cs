using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Torq.Domain.Entities;

namespace Torq.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("orders");
        b.HasKey(x => x.Id);
        b.Property(x => x.OrderNumber).HasMaxLength(32).IsRequired();
        b.HasIndex(x => x.OrderNumber).IsUnique();
        b.HasIndex(x => x.UserId);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        b.Property(x => x.Subtotal).HasColumnType("numeric(18,2)").IsRequired();
        b.Property(x => x.TaxAmount).HasColumnType("numeric(18,2)").IsRequired();
        b.Property(x => x.ShippingAmount).HasColumnType("numeric(18,2)").IsRequired();
        b.Property(x => x.TotalAmount).HasColumnType("numeric(18,2)").IsRequired();
        b.Property(x => x.Currency).HasMaxLength(3).HasDefaultValue("UAH").IsRequired();
        b.Property(x => x.ShippingAddressJson).HasColumnType("jsonb").IsRequired();
        b.Property(x => x.PaymentReference).HasMaxLength(128).IsRequired();
        b.HasMany(x => x.Items).WithOne(x => x.Order).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
