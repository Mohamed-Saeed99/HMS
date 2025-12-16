using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class AccountTypeConfiguration : IEntityTypeConfiguration<AccountType>
    {
        public void Configure(EntityTypeBuilder<AccountType> builder)
        {
            builder.ToTable("AccountTypes", schema: SchemaNames.Accounting);

            builder.HasKey(a => a.Id);

            builder.Property(a => a.NameAR)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.NameEN)
                .HasMaxLength(200);

            builder.Property(a => a.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
        }
    }
}
