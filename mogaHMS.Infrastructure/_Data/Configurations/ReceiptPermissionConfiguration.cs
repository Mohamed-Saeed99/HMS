using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class ReceiptPermissionConfiguration : IEntityTypeConfiguration<ReceiptPermission>
    {
        public void Configure(EntityTypeBuilder<ReceiptPermission> builder)
        {
            builder.ToTable("ReceiptPermissions", schema: SchemaNames.Inventory);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PermissionNumber)
                .HasMaxLength(150);

            builder.Property(x => x.DocumentNumber)
               .HasMaxLength(150);

            builder.Property(x => x.TotalAmount)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

            builder.Property(x => x.PaidAmount)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.RemainingAmount)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.Notes)
                .HasMaxLength(750);
        }
    }

    public class ReceiptPermissionItemConfiguration : IEntityTypeConfiguration<ReceiptPermissionItem>
    {
        public void Configure(EntityTypeBuilder<ReceiptPermissionItem> builder)
        {
            builder.ToTable("ReceiptPermissionItems", schema: SchemaNames.Inventory);

            builder.HasOne(x => x.ReceiptPermission)
                   .WithMany(rp => rp.Items)
                   .HasForeignKey(x => x.ReceiptPermissionId);
        }
    }

    public class ReceiptPaymentConfiguration : IEntityTypeConfiguration<ReceiptPayment>
    {
        public void Configure(EntityTypeBuilder<ReceiptPayment> builder)
        {
            builder.ToTable("ReceiptPayments", schema: SchemaNames.Inventory);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(x => x.PaymentDate)
                .IsRequired();

            builder.Property(x => x.DocumentNumber)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.PaymentType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasOne(x => x.ReceiptPermission)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.ReceiptPermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
