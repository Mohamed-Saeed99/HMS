using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class DispensePermissionConfiguration : IEntityTypeConfiguration<DispensePermission>
    {
        public void Configure(EntityTypeBuilder<DispensePermission> builder)
        {
            builder.ToTable("DispensePermissions", SchemaNames.Accounting);

            builder.Property(dp => dp.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(dp => dp.DispenseTo)
                .HasMaxLength(350);

            builder.Property(dp => dp.Notes)
                .HasMaxLength(1000);
        }
    }
}
