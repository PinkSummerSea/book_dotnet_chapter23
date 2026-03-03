using System;

namespace AutoLot.Models.Entities.Configuration;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasIndex(o => new {o.CustomerId, o.CarId}).IsUnique();
        builder.HasQueryFilter(o => o.CarNavigation!.IsDrivable);
        builder.HasOne(o => o.CarNavigation)
        .WithMany(c => c.Orders)
        .HasForeignKey(o => o.CarId)
        .HasConstraintName("FK_Orders_Inventory");
        builder.HasOne(o => o.CustomerNavigation)
        .WithMany(c => c.Orders)
        .HasForeignKey(o => o.CustomerId)
        .HasConstraintName("FK_Orders_Customers");
        builder.ToTable(b => b.IsTemporal(t =>
        {
            t.HasPeriodEnd("ValidTo");
            t.HasPeriodStart("ValidFrom");
            t.UseHistoryTable("OrdersAudit");
        }));
    }
}
