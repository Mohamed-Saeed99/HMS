using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class TreasuryMovementConfiguration : IEntityTypeConfiguration<TreasuryMovement>
    {
        public void Configure(EntityTypeBuilder<TreasuryMovement> builder)
        {
            builder.ToTable("TreasuryMovements", SchemaNames.Accounting);


        }
    }
}
