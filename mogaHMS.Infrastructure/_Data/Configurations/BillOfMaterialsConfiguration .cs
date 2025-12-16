using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class BillOfMaterialsConfiguration : IEntityTypeConfiguration<BillOfMaterial>
    {
        public void Configure(EntityTypeBuilder<BillOfMaterial> builder)
        {
            builder.HasOne(bom => bom.Product)
                .WithMany()
                .HasForeignKey(bom => bom.ProductId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(bom => bom.Item)
                .WithMany()
                .HasForeignKey(bom => bom.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(bom => bom.Unit)
                .WithMany()
                .HasForeignKey(bom => bom.UnitId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(bom => bom.CreatedBy)
                .WithMany()
                .HasForeignKey(bom => bom.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(bom => bom.UpdatedBy)
                .WithMany()
                .HasForeignKey(bom => bom.UpdatedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
