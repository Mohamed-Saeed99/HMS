using FluentValidation;
using Hospital_MS.Services.Common;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.AccountingModule;
using mogaHMS.Domain.Interfaces.Admisson;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Interfaces.Auth;
using mogaHMS.Domain.Interfaces.Dashboard;
using mogaHMS.Domain.Interfaces.Emergency;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.HMS;
using mogaHMS.Domain.Interfaces.HR_Module;
using mogaHMS.Domain.Interfaces.Inventory;
using mogaHMS.Domain.Interfaces.Labs;
using mogaHMS.Domain.Interfaces.Notifications;
using mogaHMS.Domain.Interfaces.Patients;
using mogaHMS.Domain.Interfaces.ProcurementModule;
using mogaHMS.Domain.Interfaces.Radiology;
using mogaHMS.Domain.Interfaces.Reports;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Services.Services.AccountingModule;
using mogaHMS.Services.Services.AdmissionModule;
using mogaHMS.Services.Services.AppointmentModule;
using mogaHMS.Services.Services.Auth;
using mogaHMS.Services.Services.Common;
using mogaHMS.Services.Services.Dashboard;
using mogaHMS.Services.Services.EmergencyModule;
using mogaHMS.Services.Services.EncGeneratorFunction;
using mogaHMS.Services.Services.HMS;
using mogaHMS.Services.Services.HR_Module;
using mogaHMS.Services.Services.InventoryModule;
using mogaHMS.Services.Services.LabModule;
using mogaHMS.Services.Services.Notifications;
using mogaHMS.Services.Services.PatientModule;
using mogaHMS.Services.Services.ProcurementModule;
using mogaHMS.Services.Services.RaiologyModule;
using mogaHMS.Services.Services.ReportsModule;
using mogaHMS.Services.Services.Settings;
using System.Reflection;

namespace mogaHMS.Services;

public static class ServicesModuleDependencies
{
    public static IServiceCollection AddServicesModuleDependencies(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISQLHelper, SQLHelper>();

        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IAdmissionService, AdmissionService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IEmergencyService, EmergencyService>();
        services.AddScoped<ILabOrderService, LabService>();
        services.AddScoped<IRadiologyOrderService, RadiologyService>();
        services.AddScoped<IEncounterCodeGenerator, EncounterCodeGenerator>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IMedicalService, MedicalServiceService>();
        services.AddScoped<IWardService, WardService>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IBedService, BedService>();
        services.AddScoped<IDashboardService, DashboardService>();

        ///
        services.AddScoped<IStoreTypeService, StoreTypeService>();
        services.AddScoped<IStoreService, StoreService>();


        services.AddScoped<IReceiptPermissionService, ReceiptPermissionService>();
        services.AddScoped<IMaterialIssuePermissionService, MaterialIssuePermissionService>();
        services.AddScoped<IMainGroupService, MainGroupService>();
        services.AddScoped<IItemUnitService, ItemUnitService>();
        services.AddScoped<IItemService, ItemService>();
        services.AddScoped<IItemGroupService, ItemGroupService>();
        services.AddScoped<IInventoryMonitoringService, InventoryMonitoringService>();
        services.AddScoped<IDisbursementRequestService, DisbursementRequestService>();

        //
        services.AddScoped<IAccountingGuidanceService, AccountingGuidanceService>();
        services.AddScoped<IInsuranceCompanyService, InsuranceCompanyService>();

        services.AddScoped<IAccountTreeService, AccountTreeService>();
        services.AddScoped<IAccountTypeService, AccountTypeService>();
        services.AddScoped<IBankService, BankService>();
        services.AddScoped<ICostCenterTreeService, CostCenterTreeService>();
        services.AddScoped<IDailyRestrictionService, DailyRestrictionService>();
        services.AddScoped<IDebitNoticeService, DebitNoticeService>();
        services.AddScoped<IDispensePermissionService, DispensePermissionService>();
        services.AddScoped<IRestrictionTypeService, RestrictionTypeService>();
        services.AddScoped<ISupplyReceiptService, SupplyReceiptService>();
        services.AddScoped<ITreasuryService, TreasuryService>();
        services.AddScoped<INotificationService, NotificationService>();

        //
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IPriceQuotationService, PriceQuotationService>();
        services.AddScoped<IPurchaseRequestService, PurchaseRequestService>();
        services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
        services.AddScoped<IAdditionNotificationService, AdditionNotificationService>();
        services.AddScoped<IInventoryCountService, InventoryCountService>();
        services.AddScoped<IFiscalYearService, FiscalYearService>();

        /////
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IEmployeeAdvancesService, EmployeeAdvancesService>();
        services.AddScoped<IJobDepartmentService, JobDepartmentService>();
        services.AddScoped<IJobLevelService, JobLevelService>();
        services.AddScoped<IJobTitleService, JobTitleService>();
        services.AddScoped<IPunishmentService, PunishmentService>();
        services.AddScoped<IStaffSalariesService, StaffSalariesService>();
        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<IVacationService, VacationService>();

        //
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IStoreReportService, StoreReportService>();
        services.AddScoped<IAccountReportService, AccountReportService>();
        services.AddScoped<IKpiService, KPIService>();
        services.AddScoped<IProfitsLossesReportService, ProfitsLossesReportService>();
        services.AddScoped<IEmpSalariesReportService, EmpSalariesReportService>();
        services.AddScoped<IEmpInsuranceTaxReportService, EmpInsuranceTaxReportService>();
        services.AddScoped<IEmployeeRatingReportService, EmployeeRatingReportService>();
        services.AddScoped<ICashFlowReportService, CashFlowReportService>();
        services.AddScoped<ISupplierReportService, SuppliersReportService>();
        services.AddScoped<IEmpTurnoverReportService, EmpTurnoverReportService>();
        services.AddScoped<IVacationReportService, VacationReportService>();
        services.AddScoped<IPunishmentReportService, PunishmentReportService>();
        services.AddScoped<IAttendanceReportService, AttendanceReportService>();
        services.AddScoped<ISettingsService, SettingsService>();



        services.AddMapsterConfig();

        return services;
    }

    private static IServiceCollection AddMapsterConfig(this IServiceCollection services)
    {
        var mappingConfig = TypeAdapterConfig.GlobalSettings;
        mappingConfig.Scan(Assembly.GetExecutingAssembly());

        services.AddSingleton<IMapper>(new Mapper(mappingConfig));

        return services;
    }
}