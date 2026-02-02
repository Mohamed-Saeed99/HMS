using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class MaterialIssuePermissionConfiguration : IEntityTypeConfiguration<MaterialIssuePermission>
    {
        public void Configure(EntityTypeBuilder<MaterialIssuePermission> builder)
        {
            builder.ToTable("MaterialIssuePermissions", SchemaNames.Inventory);

            builder.Property(e => e.PermissionNumber)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.DocumentNumber)
                .HasMaxLength(100);

            builder.Property(e => e.Notes)
               .HasMaxLength(850);
        }
    }
    public class MaterialIssueItemConfiguration : IEntityTypeConfiguration<MaterialIssueItem>
    {
        public void Configure(EntityTypeBuilder<MaterialIssueItem> builder)
        {
            builder.ToTable("MaterialIssueItems", schema: SchemaNames.Inventory);

            builder.HasOne(x => x.MaterialIssuePermission)
                   .WithMany(m => m.Items)
                   .HasForeignKey(x => x.MaterialIssuePermissionId);
        }
    }
}
