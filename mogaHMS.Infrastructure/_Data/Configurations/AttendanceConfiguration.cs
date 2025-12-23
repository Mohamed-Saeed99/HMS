using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder.ToTable("Attendance", SchemaNames.HR);

            builder.HasKey(a => a.Id);

            builder.HasOne(a => a.Staff)
                   .WithMany(s => s.Attendances)
                   .HasForeignKey(a => a.StaffId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Branch)
                   .WithMany(b => b.Attendances)
                   .HasForeignKey(a => a.BranchId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(a => a.Status)
                   .HasConversion<int>();

            builder.Property(a => a.NetDays)
                   .HasColumnType("decimal(10,2)");

            builder.Property(a => a.Month)
                   .IsRequired();

            builder.Property(a => a.Year)
                   .IsRequired();

            builder.Property(a => a.VisaCode)
                   .HasMaxLength(50);

            builder.Property(a => a.ShiftHours)
                   .HasColumnType("decimal(10,2)");


            builder.Property(a => a.DaysNumbers)
                   .HasColumnType("decimal(10,2)");

            builder.Property(a => a.RequiredHours)
                   .HasColumnType("decimal(10,2)");

            builder.Property(a => a.ActualDays)
                   .HasColumnType("decimal(10,2)");

            builder.Property(a => a.FinerprintHours)
                   .HasColumnType("decimal(10,2)");

            builder.Property(a => a.OfficalHolidays)
                   .HasColumnType("decimal(10,2)");

            builder.Property(a => a.TotalDays)
                   .HasColumnType("decimal(10,2)");

            builder.Property(a => a.Fridays)
                   .HasColumnType("decimal(10,2)");

            builder.Property(a => a.AdditionalOrDiscount)
                   .HasColumnType("decimal(10,2)");
        }
    }
}
