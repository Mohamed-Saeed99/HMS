using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class InsuranceCompanyConfiguration : IEntityTypeConfiguration<InsuranceCompany>
    {
        public void Configure(EntityTypeBuilder<InsuranceCompany> builder)
        {
            builder.ToTable("InsuranceCompanies");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.Phone)
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasMaxLength(200);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasMany(x => x.Plans)
                .WithOne(x => x.InsuranceCompany)
                .HasForeignKey(x => x.InsuranceCompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class InsurancePlanConfiguration : IEntityTypeConfiguration<InsurancePlan>
    {
        public void Configure(EntityTypeBuilder<InsurancePlan> builder)
        {
            builder.ToTable("InsurancePlans");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ContractName)
                .HasMaxLength(200);

            builder.Property(x => x.StartDate)
                .IsRequired();

            builder.Property(x => x.EndDate)
                .IsRequired();

            builder.Property(x => x.DefaultCoveragePercentage)
                .HasColumnType("decimal(5,2)")
                .IsRequired();

            builder.Property(x => x.DefaultPatientSharePercentage)
                .HasColumnType("decimal(5,2)")
                .IsRequired();

            builder.Property(x => x.RequiresApproval)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasMany(x => x.Categories)
                .WithOne(x => x.InsurancePlan)
                .HasForeignKey(x => x.InsurancePlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class InsuranceCategoryConfiguration : IEntityTypeConfiguration<InsuranceCategory>
    {
        public void Configure(EntityTypeBuilder<InsuranceCategory> builder)
        {
            builder.ToTable("InsuranceCategories");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.CoveragePercentage)
                .HasColumnType("decimal(5,2)")
                .IsRequired();

            builder.Property(x => x.PatientSharePercentage)
                .HasColumnType("decimal(5,2)")
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
        }
    }

    public class PatientInsuranceConfiguration : IEntityTypeConfiguration<PatientInsurance>
    {
        public void Configure(EntityTypeBuilder<PatientInsurance> builder)
        {
            builder.ToTable("PatientInsurance");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PolicyNumber)
                .IsRequired()
                .HasMaxLength(100);


            builder.Property(x => x.IsPrimary)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.InsuranceCompany)
                .WithMany()
                .HasForeignKey(x => x.InsuranceCompanyId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.InsurancePlan)
                .WithMany()
                .HasForeignKey(x => x.InsurancePlanId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.InsuranceCategory)
                .WithMany()
                .HasForeignKey(x => x.InsuranceCategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
