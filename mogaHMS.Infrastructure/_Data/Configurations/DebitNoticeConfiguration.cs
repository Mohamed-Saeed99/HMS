using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class DebitNoticeConfiguration : IEntityTypeConfiguration<DebitNotice>
    {
        public void Configure(EntityTypeBuilder<DebitNotice> builder)
        {
            builder.HasOne(dn => dn.Account)
                .WithMany()
                .HasForeignKey(dn => dn.AccountId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(dn => dn.Bank)
                .WithMany()
                .HasForeignKey(dn => dn.BankId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(dn => dn.DailyRestriction)
                .WithMany()
                .HasForeignKey(dn => dn.DailyRestrictionId)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
