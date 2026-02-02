using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class VacationConfiguration : IEntityTypeConfiguration<Vacation>
    {
        public void Configure(EntityTypeBuilder<Vacation> builder)
        {

            builder.ToTable("Vacations", SchemaNames.HR);


            builder.HasKey(x => x.VacationId);


            builder.Property(x => x.Type)
                   .HasConversion<int?>()
                   .IsRequired(false);

            builder.Property(x => x.FromDate).IsRequired();
            builder.Property(x => x.ToDate).IsRequired();
            builder.Property(x => x.LastDayWork).IsRequired();
            builder.Property(x => x.Period).IsRequired(false);
            builder.Property(x => x.VacationMonth).IsRequired(false);
            builder.Property(x => x.WorkflowStatusId).IsRequired(false);
            builder.Property(x => x.RequestDate).IsRequired(false);
            builder.Property(x => x.LastJoinDate).IsRequired(false);

            builder.Property(x => x.Notes)
                   .HasMaxLength(1000)
                   .IsRequired(false);


            builder.HasOne(x => x.Staff)
                   .WithMany()
                   .HasForeignKey(x => x.StaffId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
