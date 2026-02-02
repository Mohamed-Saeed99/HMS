using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class StaffConfiguration : IEntityTypeConfiguration<Staff>
    {
        public void Configure(EntityTypeBuilder<Staff> builder)
        {
            builder.ToTable("Staff", SchemaNames.HR);

            builder.Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(s => s.PhoneNumber)
                .HasMaxLength(50);

            // Optional fields with max lengths
            builder.Property(s => s.Code)
                .HasMaxLength(250);

            builder.Property(s => s.Email)
                .HasMaxLength(100);

            builder.Property(s => s.NationalId)
                .HasMaxLength(250);

            builder.Property(s => s.Address)
                .HasMaxLength(500);

            builder.Property(s => s.Notes)
                .HasMaxLength(1000);

            builder.Property(s => s.VisaCode)
                .HasMaxLength(250);

            // Decimal precision configuration
            builder.Property(s => s.BasicSalary)
                .HasPrecision(18, 2);

            builder.Property(s => s.NetSalary)
                .HasPrecision(18, 2);

            builder.Property(s => s.Allowances)
                .HasPrecision(18, 2);

            builder.HasOne(s => s.UserLogin)
               .WithMany()
               .HasForeignKey(s => s.UserLoginId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => s.UserLoginId)
                .IsUnique()
                .HasFilter("[UserLoginId] IS NOT NULL");

        }
    }

}
