using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class ManufacturingOrderConfiguration : IEntityTypeConfiguration<ManufacturingOrder>
    {
        public void Configure(EntityTypeBuilder<ManufacturingOrder> builder)
        {
            builder.ToTable("ManufacturingOrders");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.RequiredQuantity)
                   .HasColumnType("decimal(18,2)");

            builder.Property(x => x.ProducedQuantity)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

            builder.Property(x => x.IsUrgent)
                   .HasDefaultValue(false);

            builder.Property(x => x.OrderStatus)
                   .HasConversion<string>()
                   .IsRequired();

            builder.HasOne(x => x.Product)
                   .WithMany()
                   .HasForeignKey(x => x.ProductId);

            builder.HasOne(x => x.DailyRestriction)
                   .WithMany()
                   .HasForeignKey(x => x.DailyRestrictionId)
                   .IsRequired(false);

            builder.HasMany(x => x.ManufacturingOrderItems)
                   .WithOne(x => x.ManufacturingOrder)
                   .HasForeignKey(x => x.ManufacturingOrderId);
        }
    }

    public class ManufacturingOrderItemConfiguration : IEntityTypeConfiguration<ManufacturingOrderItem>
    {
        public void Configure(EntityTypeBuilder<ManufacturingOrderItem> builder)
        {
            builder.ToTable("ManufacturingOrderItems");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.QuantityRequired)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(x => x.LossPercentage)
                   .HasColumnType("decimal(5,2)");

            builder.HasOne(x => x.Item)
                   .WithMany()
                   .HasForeignKey(x => x.ItemId)
                   .OnDelete(DeleteBehavior.Restrict); 


            builder.HasOne(x => x.Unit)
                   .WithMany()
                   .HasForeignKey(x => x.UnitId)
                   .OnDelete(DeleteBehavior.Restrict); 

 
            builder.HasOne(x => x.ManufacturingOrder)
                   .WithMany()
                   .HasForeignKey(x => x.ManufacturingOrderId)
                   .OnDelete(DeleteBehavior.Restrict); 


            builder.HasOne(x => x.CreatedBy)
                   .WithMany()
                   .HasForeignKey(x => x.CreatedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.UpdatedBy)
                   .WithMany()
                   .HasForeignKey(x => x.UpdatedById)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }



    public class ManufacturingOrderOperationConfiguration : IEntityTypeConfiguration<ManufacturingOrderOperation>
    {
        public void Configure(EntityTypeBuilder<ManufacturingOrderOperation> builder)
        {
            builder.ToTable("ManufacturingOrderOperations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.OperationName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(x => x.Sequence)
                   .IsRequired();

            builder.Property(x => x.ExpectedHours)
                   .HasColumnType("decimal(8,2)")
                   .IsRequired(false);

            builder.Property(x => x.Status)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(x => x.StartedAt)
                   .IsRequired(false);

            builder.Property(x => x.EndedAt)
                   .IsRequired(false);

            builder.HasOne(x => x.ManufacturingOrder)
                   .WithMany(x => x.Operations)
                   .HasForeignKey(x => x.ManufacturingOrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Operation)
                   .WithMany()
                   .HasForeignKey(x => x.OperationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ManufacturingOrderId);

            builder.HasIndex(x => x.OperationId);

            builder.HasIndex(x => x.Status);

            builder.HasIndex(x => x.Sequence);

            builder.HasIndex(x => new { x.ManufacturingOrderId, x.Sequence })
                   .IsUnique(false);

            builder.HasIndex(x => new { x.Status, x.StartedAt })
                   .IsUnique(false)
                   .HasFilter("[Status] IN ('InProgress', 'Pending')");
        }
    }
}
