using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
        {
            builder.ToTable("PurchaseOrders", schema: SchemaNames.Procurement);

            builder.Property(po => po.OrderNumber)
                .IsRequired()
                .HasMaxLength(60);

            builder.Property(po => po.ReferenceNumber)
                .HasMaxLength(50);

            builder.Property(po => po.Description)
                .HasMaxLength(500);
        }
    }

}
