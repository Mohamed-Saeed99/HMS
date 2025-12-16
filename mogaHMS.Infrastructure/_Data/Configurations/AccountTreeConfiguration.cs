using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class AccountTreeConfiguration : IEntityTypeConfiguration<AccountTree>
    {
        public void Configure(EntityTypeBuilder<AccountTree> builder)
        {
            builder.ToTable("AccountTree", schema: SchemaNames.Accounting);
            builder.HasKey(a => a.Id);
            builder.Property(a => a.AccountNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(a => a.NameAR)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.NameEN)
                .HasMaxLength(200);


            builder.Property(a => a.PreDebit)
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.PreCredit)
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.AllowPosting)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(a => a.IsParent)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(a => a.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(a => a.AccountNature)
                .IsRequired()
                .HasConversion<int>()
                .HasColumnType("int");
        }
    }
}
