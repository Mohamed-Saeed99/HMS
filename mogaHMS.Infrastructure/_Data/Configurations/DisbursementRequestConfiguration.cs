using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class DisbursementRequestConfiguration : IEntityTypeConfiguration<DisbursementRequest>
    {
        public void Configure(EntityTypeBuilder<DisbursementRequest> builder)
        {
            builder.ToTable("DisbursementRequests", SchemaNames.Inventory);

            builder.Property(x => x.Number)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Notes)
                .HasMaxLength(1000);

            builder.Property(x => x.Date)
                .IsRequired(false);

            builder.Property(x => x.TargetId)
                .IsRequired(false);

            builder.HasMany(x => x.Items)
                .WithOne(x => x.DisbursementRequest)
                .HasForeignKey(x => x.DisbursementRequestId);

            builder.HasIndex(x => x.Number)
                .IsUnique();
        }
    }
}
