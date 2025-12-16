using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class DisbursementRequestItemConfiguration : IEntityTypeConfiguration<DisbursementRequestItem>
    {
        public void Configure(EntityTypeBuilder<DisbursementRequestItem> builder)
        {
            builder.ToTable("DisbursementRequestItems", SchemaNames.Inventory);

            builder.Property(x => x.Id)
                .IsRequired();

            builder.Property(x => x.Quantity)
                .IsRequired();

            builder.HasOne(x => x.DisbursementRequest)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.DisbursementRequestId);

            builder.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId);

            builder.HasIndex(x => new { x.DisbursementRequestId, x.ItemId });
        }
    }
}
