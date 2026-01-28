using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Interfaces.Common;
using mogaHMS.Infrastructure._Data.Configurations;
using System.Reflection.Emit;

namespace mogaHMS.Infrastructure._Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    private readonly ICurrentUserService? _currentUserService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService? currentUserService = null)
        : base(options)
    {
        _currentUserService = currentUserService;
    }
    public DbSet<SystemSetting> SystemSetting => Set<SystemSetting>();

    public DbSet<AccountTree> AccountTree => Set<AccountTree>();
    public DbSet<Admission> Admissions => Set<Admission>();
    public DbSet<AdmissionCharge> AdmissionCharges => Set<AdmissionCharge>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Bed> Beds => Set<Bed>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<ShiftMedicalService> ShiftMedicalServices => Set<ShiftMedicalService>();
    public DbSet<CostCenterTree> CostCenterTree => Set<CostCenterTree>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
    public DbSet<DoctorMonthlyStatement> DoctorMonthlyStatements => Set<DoctorMonthlyStatement>();
    public DbSet<DoctorRating> DoctorRatings => Set<DoctorRating>();
    public DbSet<DoctorFinancialSetting> DoctorFinancialSettings => Set<DoctorFinancialSetting>();
    public DbSet<DoctorFinancialTransaction> DoctorFinancialTransactions => Set<DoctorFinancialTransaction>();
    public DbSet<DoctorMedicalService> DoctorMedicalService => Set<DoctorMedicalService>();
    public DbSet<EmergencyVisit> EmergencyVisits => Set<EmergencyVisit>();
    public DbSet<Encounter> Encounters => Set<Encounter>();
    public DbSet<InsuranceCompany> InsuranceCompanies => Set<InsuranceCompany>();
    public DbSet<InsuranceCategory> InsuranceCategories => Set<InsuranceCategory>();
    public DbSet<InsurancePlan> InsurancePlans => Set<InsurancePlan>();
    public DbSet<PatientInsurance> PatientInsurance => Set<PatientInsurance>();

    public DbSet<MedicalService> MedicalServices => Set<MedicalService>();
    public DbSet<LabOrder> LabOrders => Set<LabOrder>();
    public DbSet<LabResult> LabResults => Set<LabResult>();
    public DbSet<RadiologyOrder> RadiologyOrders => Set<RadiologyOrder>();
    public DbSet<RadiologyResult> RadiologyResults => Set<RadiologyResult>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<PatientMedicalHistory> PatientMedicalHistory => Set<PatientMedicalHistory>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<LabResultAttachment> LabResultAttachments => Set<LabResultAttachment>();
    public DbSet<RadiologyResultAttachment> RadiologyResultAttachments => Set<RadiologyResultAttachment>();


    //////////
    public DbSet<StoreType> StoreTypes => Set<StoreType>();
    public DbSet<Store> Stores => Set<Store>();

    public DbSet<DailyRestriction> DailyRestrictions => Set<DailyRestriction>();

    public DbSet<DailyRestrictionDetail> DailyRestrictionDetails => Set<DailyRestrictionDetail>();
    public DbSet<DisbursementRequest> DisbursementRequests => Set<DisbursementRequest>();
    public DbSet<DisbursementRequestItem> DisbursementRequestItems => Set<DisbursementRequestItem>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<ItemGroup> ItemGroups => Set<ItemGroup>();
    public DbSet<ItemUnit> ItemUnits => Set<ItemUnit>();
    public DbSet<MainGroup> MainGroups => Set<MainGroup>();
    public DbSet<PriceQuotation> PriceQuotations => Set<PriceQuotation>();
    public DbSet<PriceQuotationItem> PriceQuotationItems => Set<PriceQuotationItem>();

    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();
    public DbSet<PurchaseRequestItem> PurchaseRequestItems => Set<PurchaseRequestItem>();
    public DbSet<ReceiptPermission> ReceiptPermissions => Set<ReceiptPermission>();
    public DbSet<ReceiptPermissionItem> ReceiptPermissionItems => Set<ReceiptPermissionItem>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<AccountType> AccountTypes => Set<AccountType>();
    public DbSet<AccountingGuidance> AccountingGuidances => Set<AccountingGuidance>();

    public DbSet<Bank> Banks => Set<Bank>();

    public DbSet<Treasury> Treasuries => Set<Treasury>();
    public DbSet<TreasuryMovement> TreasuryMovements => Set<TreasuryMovement>();
    public DbSet<TreasuryOperation> TreasuryOperations => Set<TreasuryOperation>();
    public DbSet<Branch> Branchs => Set<Branch>();
    public DbSet<AdditionNotice> AdditionNotices => Set<AdditionNotice>();
    public DbSet<FiscalYear> FiscalYears => Set<FiscalYear>();

    public DbSet<DebitNotice> DebitNotices => Set<DebitNotice>();

    public DbSet<Staff> Staffs => Set<Staff>();
    public DbSet<UserFeature> StaffFeature => Set<UserFeature>();


    public DbSet<StaffTreasury> StaffTreasuries => Set<StaffTreasury>();

    public DbSet<StaffAttachments> StaffAttachments => Set<StaffAttachments>();

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<BillOfMaterial> BillOfMaterials => Set<BillOfMaterial>();
    public DbSet<ProductionOperationTemplate> ProductionOperationTemplates => Set<ProductionOperationTemplate>();
    public DbSet<ManufacturingOrder> ManufacturingOrders => Set<ManufacturingOrder>();
    public DbSet<ManufacturingOrderItem> ManufacturingOrderItems => Set<ManufacturingOrderItem>();

    public DbSet<ManufacturingOrderOperation> ManufacturingOrderOperations => Set<ManufacturingOrderOperation>();
    public DbSet<MaterialIssuePermission> MaterialIssuePermissions => Set<MaterialIssuePermission>();
    public DbSet<MaterialIssueItem> MaterialIssueItems => Set<MaterialIssueItem>();
    public DbSet<MaterialIssueBatch> MaterialIssueBatchs => Set<MaterialIssueBatch>();
    public DbSet<InventoryCount> InventoryCounts => Set<InventoryCount>();
    public DbSet<InventoryCountItem> InventoryCountItems => Set<InventoryCountItem>();


    public DbSet<DispensePermission> DispensePermissions => Set<DispensePermission>();
    public DbSet<RestrictionType> RestrictionTypes => Set<RestrictionType>();

    public DbSet<SupplyReceipt> SupplyReceipts => Set<SupplyReceipt>();

    public DbSet<Tax> Taxes => Set<Tax>();
    public DbSet<SalesQuotation> SalesQuotations => Set<SalesQuotation>();
    public DbSet<QuotationItem> QuotationItems => Set<QuotationItem>();

    public DbSet<PaymentTerm> PaymentTerms => Set<PaymentTerm>();

    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    public DbSet<InvoicePayment> InvoicePayments => Set<InvoicePayment>();

    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<AttendanceSalary> AttendanceSalaries => Set<AttendanceSalary>();
    public DbSet<EmployeeAdvance> EmployeeAdvances => Set<EmployeeAdvance>();
    public DbSet<EmployeeSalary> EmployeeSalaries => Set<EmployeeSalary>();

    public DbSet<AdvanceType> AdvanceTypes => Set<AdvanceType>();

    public DbSet<JobDepartment> JobDepartments => Set<JobDepartment>();
    public DbSet<JobLevel> JobLevels => Set<JobLevel>();
    public DbSet<JobTitle> JobTitles => Set<JobTitle>();
    public DbSet<Punishment> Punishments => Set<Punishment>();
    public DbSet<Vacation> Vacations => Set<Vacation>();

    public DbSet<Notification> Notifications => Set<Notification>();


    public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            var userId = _currentUserService?.UserId;

            if (entry.State == EntityState.Added)
            {
                if (!string.IsNullOrWhiteSpace(userId))
                    entry.Property(e => e.CreatedById).CurrentValue = userId;
            }
            else if (entry.State == EntityState.Modified)
            {
                if (!string.IsNullOrWhiteSpace(userId))
                    entry.Property(e => e.UpdatedById).CurrentValue = userId;

                entry.Property(e => e.UpdatedOn).CurrentValue = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Admission>()
            .HasOne(a => a.Encounter)
            .WithOne(e => e.Admission)
            .HasForeignKey<Admission>(a => a.EncounterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Admission>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Admissions)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Admission>()
            .HasOne(a => a.Room)
            .WithMany()
            .HasForeignKey(a => a.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Admission>()
            .HasOne(a => a.Bed)
            .WithMany()
            .HasForeignKey(a => a.BedId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Admission>()
            .HasOne(a => a.Doctor)
            .WithMany()
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Invoice>()
            .HasOne(i => i.Patient)
            .WithMany()
            .HasForeignKey(i => i.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Invoice>()
            .HasOne(i => i.Appointment)
            .WithMany()
            .HasForeignKey(i => i.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<InsurancePlan>()
        .HasOne(p => p.InsuranceCompany)
        .WithMany(c => c.Plans)
        .HasForeignKey(p => p.InsuranceCompanyId)
        .OnDelete(DeleteBehavior.Cascade);

        // ================= InsurancePlan -> InsuranceCategory =================
        builder.Entity<InsuranceCategory>()
            .HasOne(c => c.InsurancePlan)
            .WithMany(p => p.Categories)
            .HasForeignKey(c => c.InsurancePlanId)
            .OnDelete(DeleteBehavior.Cascade);

        // ================= PatientInsurance -> Patient =================
        builder.Entity<PatientInsurance>()
            .HasOne(pi => pi.Patient)
            .WithMany()
            .HasForeignKey(pi => pi.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // ================= PatientInsurance -> InsuranceCompany =================
        builder.Entity<PatientInsurance>()
            .HasOne(pi => pi.InsuranceCompany)
            .WithMany()
            .HasForeignKey(pi => pi.InsuranceCompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        // ================= PatientInsurance -> InsurancePlan =================
        builder.Entity<PatientInsurance>()
            .HasOne(pi => pi.InsurancePlan)
            .WithMany()
            .HasForeignKey(pi => pi.InsurancePlanId)
            .OnDelete(DeleteBehavior.NoAction);

        // ================= PatientInsurance -> InsuranceCategory =================
        builder.Entity<PatientInsurance>()
            .HasOne(pi => pi.InsuranceCategory)
            .WithMany()
            .HasForeignKey(pi => pi.InsuranceCategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.ApplyConfiguration(new AccountTreeConfiguration());
        builder.ApplyConfiguration(new AccountTypeConfiguration());
        builder.ApplyConfiguration(new BankConfiguration());
        builder.ApplyConfiguration(new BillOfMaterialsConfiguration());
        builder.ApplyConfiguration(new CostCenterTreeConfiguration());
        builder.ApplyConfiguration(new DailyRestrictionConfiguration());
        builder.ApplyConfiguration(new DailyRestrictionDetailConfiguration());
        builder.ApplyConfiguration(new DebitNoticeConfiguration());
        builder.ApplyConfiguration(new DisbursementRequestConfiguration());
        builder.ApplyConfiguration(new DisbursementRequestItemConfiguration());
        builder.ApplyConfiguration(new DispensePermissionConfiguration());
        builder.ApplyConfiguration(new ItemConfiguration());
        builder.ApplyConfiguration(new ItemBatchConfiguration());
        builder.ApplyConfiguration(new MaterialIssueBatchConfiguration());
        builder.ApplyConfiguration(new ItemAverageCostConfiguration());
        builder.ApplyConfiguration(new ItemGroupConfiguration());
        builder.ApplyConfiguration(new ItemUnitConfiguration());
        builder.ApplyConfiguration(new MainGroupConfiguration());
        builder.ApplyConfiguration(new ManufacturingOrderConfiguration());
        builder.ApplyConfiguration(new ManufacturingOrderItemConfiguration());
        builder.ApplyConfiguration(new ManufacturingOrderOperationConfiguration());
        builder.ApplyConfiguration(new MaterialIssuePermissionConfiguration());
        builder.ApplyConfiguration(new MaterialIssueItemConfiguration());
        builder.ApplyConfiguration(new PriceQuotationConfiguration());
        builder.ApplyConfiguration(new ReceiptPermissionConfiguration());
        builder.ApplyConfiguration(new ReceiptPermissionItemConfiguration());
        builder.ApplyConfiguration(new TreasuryConfiguration());
        builder.ApplyConfiguration(new TreasuryMovementConfiguration());
        builder.ApplyConfiguration(new TreasuryOperationConfiguration());
        builder.ApplyConfiguration(new PurchaseRequestConfiguration());
        builder.ApplyConfiguration(new PurchaseOrderConfiguration());
        builder.ApplyConfiguration(new NotificationConfiguration());


        builder.Entity<AdditionNotice>()
.HasOne(an => an.Bank)
.WithMany()
.HasForeignKey(an => an.BankId)
.OnDelete(DeleteBehavior.Restrict);

        builder.Entity<AdditionNotice>()
            .HasOne(an => an.Account)
            .WithMany()
            .HasForeignKey(an => an.AccountId)
            .OnDelete(DeleteBehavior.Restrict);




    }

}
