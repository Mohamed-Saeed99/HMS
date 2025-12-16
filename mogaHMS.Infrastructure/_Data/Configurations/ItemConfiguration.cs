using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class ItemConfiguration : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.ToTable("Items", SchemaNames.Inventory);

            builder.Property(i => i.Name)
                   .IsRequired()
                   .HasMaxLength(200);
            builder.HasIndex(i => i.Name).IsUnique();
            builder.HasMany(i => i.Batches)
                  .WithOne(b => b.Item)
                  .HasForeignKey(b => b.ItemId);
        }
    }
    public class ItemBatchConfiguration : IEntityTypeConfiguration<ItemBatch>
    {
        public void Configure(EntityTypeBuilder<ItemBatch> builder)
        {
            builder.ToTable("ItemBatches", SchemaNames.Inventory);
            builder.Property(b => b.UnitCost).HasPrecision(18, 4);
            builder.Property(b => b.Quantity).HasPrecision(18, 4);
            builder.Property(b => b.RemainingQuantity).HasPrecision(18, 4);
        }
    }

    public class MaterialIssueBatchConfiguration : IEntityTypeConfiguration<MaterialIssueBatch>
    {
        public void Configure(EntityTypeBuilder<MaterialIssueBatch> builder)
        {
            builder.ToTable("MaterialIssueBatches", SchemaNames.Inventory);
            builder.HasOne(mib => mib.MaterialIssueItem)
                   .WithMany(mi => mi.Batches)
                   .HasForeignKey(mib => mib.MaterialIssueItemId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(mib => mib.ItemBatch)
                   .WithMany()
                   .HasForeignKey(mib => mib.ItemBatchId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(b => b.Quantity).HasPrecision(18, 4);
            builder.Property(b => b.UnitCost).HasPrecision(18, 4);
        }
    }

    public class ItemAverageCostConfiguration : IEntityTypeConfiguration<ItemAverageCost>
    {
        public void Configure(EntityTypeBuilder<ItemAverageCost> builder)
        {
            builder.ToTable("ItemAverageCosts", SchemaNames.Inventory);
            builder.Property(x => x.AverageCost)
                .HasColumnType("decimal(18,6)")
                .IsRequired();

            builder.Property(x => x.AverageDate)
                .IsRequired();

            builder.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.ItemId)
                .IsUnique(false);

            builder.HasIndex(x => x.AverageDate)
                .IsUnique(false);

            builder.HasIndex(x => new { x.ItemId, x.AverageDate })
                .IsUnique(false);

            builder.HasIndex(x => new { x.ItemId, x.AverageDate })
                .HasDatabaseName("IX_ItemAverageCost_ItemId_Date");

        }
    }
}
