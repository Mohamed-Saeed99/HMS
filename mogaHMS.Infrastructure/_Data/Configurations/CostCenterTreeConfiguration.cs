using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class CostCenterTreeConfiguration : IEntityTypeConfiguration<CostCenterTree>
    {
        public void Configure(EntityTypeBuilder<CostCenterTree> builder)
        {
            builder.ToTable("CostCenterTree", schema: SchemaNames.Accounting);
            builder.HasKey(c => c.Id);

            builder.Property(c => c.CostCenterNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.NameAR)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.NameEN)
                .HasMaxLength(200);

            builder.Property(c => c.CostLevel)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(c => c.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(c => c.IsParent)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(c => c.AllowPosting)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(c => c.IsExpenses)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(c => c.DisplayOrder)
                .HasDefaultValue(0);
        }
    }
}
