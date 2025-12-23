using mogaHMS.Domain.Contracts.Dashboard;
using mogaHMS.Domain.Interfaces.Dashboard;
using mogaHMS.Domain.Interfaces.EncGenerator;
using System.Globalization;

namespace mogaHMS.Services.Services.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncounterCodeGenerator _encService;
    public DashboardService(IUnitOfWork unitOfWork, IEncounterCodeGenerator encounterCodeGenerator)
    {
        _unitOfWork = unitOfWork;
        _encService = encounterCodeGenerator;
    }
    public async Task<ApiResponse<DashboardMetricsResponse>> GetDashboardMetricsAsync(
        string? month,
        CancellationToken cancellationToken = default)
    {
        if (!TryParseMonth(month, out var parsedMonth))
            return ApiResponse<DashboardMetricsResponse>
                .Failure(AppErrors.TransactionFailed);

        var totalBeds = await _unitOfWork.Repository<Bed>()
            .CountAsync(_ => true, cancellationToken);

        var occupiedBeds = await _unitOfWork.Repository<Bed>()
            .CountAsync(b =>
                b.Status == BedStatus.NotAvailable ||
                b.Status == BedStatus.UnderMaintenance,
                cancellationToken);

        var bedOccupancyRate = totalBeds == 0
            ? 0
            : Math.Round((decimal)occupiedBeds / totalBeds * 100, 1);

        var activeDoctors = await _unitOfWork.Repository<Doctor>()
            .CountAsync(d => d.Status == StaffStatus.Active, cancellationToken);

        var currentPatients = await _unitOfWork.Repository<Patient>()
            .CountAsync(_ => true, cancellationToken);

        var today = DateTime.UtcNow.Date;

        var todayActivities =
            await _unitOfWork.Repository<Appointment>()
                .CountAsync(a =>
                    a.AppointmentDate.HasValue &&
                    a.AppointmentDate.Value.Date == today, cancellationToken)

            + await _unitOfWork.Repository<Encounter>()
                .CountAsync(e =>
                    e.Type == EncounterType.Emergency &&
                    e.CreatedOn.Date == today, cancellationToken)

            + await _unitOfWork.Repository<LabOrder>()
                .CountAsync(l =>
                    l.AppointmentDate.HasValue &&
                    l.AppointmentDate.Value.Date == today, cancellationToken)

            + await _unitOfWork.Repository<RadiologyOrder>()
                .CountAsync(r =>
                    r.AppointmentDate.HasValue &&
                    r.AppointmentDate.Value.Date == today, cancellationToken)

            + await _unitOfWork.Repository<Admission>()
                .CountAsync(a =>
                    a.AdmissionDate.Date == today, cancellationToken);

        var startDate = new DateTime(parsedMonth.Year, parsedMonth.Month, 1);
        var endDate = startDate.AddMonths(1).AddTicks(-1);

        var totalActivities =
            await _unitOfWork.Repository<Appointment>()
                .CountAsync(a =>
                    a.AppointmentDate.HasValue &&
                    a.AppointmentDate.Value >= startDate &&
                    a.AppointmentDate.Value <= endDate, cancellationToken)

            + await _unitOfWork.Repository<Encounter>()
                .CountAsync(e =>
                    e.Type == EncounterType.Emergency &&
                    e.CreatedOn >= startDate &&
                    e.CreatedOn <= endDate, cancellationToken)

            + await _unitOfWork.Repository<LabOrder>()
                .CountAsync(l =>
                    l.AppointmentDate.HasValue &&
                    l.AppointmentDate.Value >= startDate &&
                    l.AppointmentDate.Value <= endDate, cancellationToken)

            + await _unitOfWork.Repository<RadiologyOrder>()
                .CountAsync(r =>
                    r.AppointmentDate.HasValue &&
                    r.AppointmentDate.Value >= startDate &&
                    r.AppointmentDate.Value <= endDate, cancellationToken)

            + await _unitOfWork.Repository<Admission>()
                .CountAsync(a =>
                    a.AdmissionDate >= startDate &&
                    a.AdmissionDate <= endDate, cancellationToken);

        var completedActivities =
            await _unitOfWork.Repository<Appointment>()
                .CountAsync(a =>
                    a.Status == AppointmentStatus.Completed &&
                    a.AppointmentDate.HasValue &&
                    a.AppointmentDate.Value >= startDate &&
                    a.AppointmentDate.Value <= endDate, cancellationToken)

            + await _unitOfWork.Repository<Admission>()
                .CountAsync(a =>
                    a.Status == AdmissionStatus.Discharged &&
                    a.AdmissionDate >= startDate &&
                    a.AdmissionDate <= endDate, cancellationToken);

        var completedRate = totalActivities == 0
            ? 0
            : Math.Round((decimal)completedActivities / totalActivities * 100, 1);

        var currentMonthChart =
            await GetDailyActivitiesForMonth(parsedMonth, cancellationToken);

        var previousMonthChart =
            await GetDailyActivitiesForMonth(parsedMonth.AddMonths(-1), cancellationToken);

        var response = new DashboardMetricsResponse
        {
            BedOccupancyRate = bedOccupancyRate,
            ActiveDoctors = activeDoctors,
            CurrentPatients = currentPatients,
            AppointmentsCount = todayActivities,
            CompletedAppointmentsRate = completedRate,
            CurrentMonthAppointments = currentMonthChart,
            PreviousMonthAppointments = previousMonthChart
        };

        return ApiResponse<DashboardMetricsResponse>
            .Success(AppErrors.Success, response);
    }



    private async Task<Dictionary<string, int>> GetDailyActivitiesForMonth(DateTime month,CancellationToken cancellationToken)
    {
        var startDate = new DateTime(month.Year, month.Month, 1);
        var endDate = startDate.AddMonths(1).AddTicks(-1);

        var appointmentData = await _unitOfWork.Repository<Appointment>()
            .Query(a =>
                a.AppointmentDate.HasValue &&
                a.AppointmentDate.Value >= startDate &&
                a.AppointmentDate.Value <= endDate)
            .GroupBy(a => a.AppointmentDate!.Value.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var emergencyData = await _unitOfWork.Repository<Encounter>()
            .Query(e =>
                e.Type == EncounterType.Emergency &&
                e.CreatedOn >= startDate &&
                e.CreatedOn <= endDate)
            .GroupBy(e => e.CreatedOn.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var labData = await _unitOfWork.Repository<LabOrder>()
            .Query(l =>
                l.AppointmentDate.HasValue &&
                l.AppointmentDate.Value >= startDate &&
                l.AppointmentDate.Value <= endDate)
            .GroupBy(l => l.AppointmentDate!.Value.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var radiologyData = await _unitOfWork.Repository<RadiologyOrder>()
            .Query(r =>
                r.AppointmentDate.HasValue &&
                r.AppointmentDate.Value >= startDate &&
                r.AppointmentDate.Value <= endDate)
            .GroupBy(r => r.AppointmentDate!.Value.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);


        var daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);

        return Enumerable
            .Range(1, daysInMonth)
            .Select(day => new DateTime(month.Year, month.Month, day))
            .ToDictionary(
                d => d.ToString("d/M"),
                d =>
                    (appointmentData.FirstOrDefault(x => x.Date == d)?.Count ?? 0)
                  + (emergencyData.FirstOrDefault(x => x.Date == d)?.Count ?? 0)
                  + (labData.FirstOrDefault(x => x.Date == d)?.Count ?? 0)
                  + (radiologyData.FirstOrDefault(x => x.Date == d)?.Count ?? 0)
            );
    }


    public async Task<ApiResponse<Dictionary<string, int>>>GetAppointmentCountsByMedicalServiceAsync(string? month,CancellationToken cancellationToken = default)
    {
        if (!TryParseMonth(month, out var parsedMonth))
            return ApiResponse<Dictionary<string, int>>
                .Failure(AppErrors.TransactionFailed);

        var startDate = new DateTime(parsedMonth.Year, parsedMonth.Month, 1);
        var endDate = startDate.AddMonths(1).AddTicks(-1);

        var services = _unitOfWork.Repository<MedicalService>().Query();
        var details = _unitOfWork.Repository<MedicalServiceDetail>().Query();

        var result = await services
            .GroupJoin(
                details,
                ms => ms.Id,
                d => d.MedicalServiceId,
                (ms, dts) => new
                {
                    ServiceName = ms.Name,
                    Count = dts.Count(d =>
                        (d.Appointment != null &&
                         d.Appointment.AppointmentDate.HasValue &&
                         d.Appointment.AppointmentDate.Value >= startDate &&
                         d.Appointment.AppointmentDate.Value <= endDate)

                        || (d.LabOrder != null &&
                            d.LabOrder.AppointmentDate.HasValue &&
                            d.LabOrder.AppointmentDate.Value >= startDate &&
                            d.LabOrder.AppointmentDate.Value <= endDate)

                        || (d.RadiologyOrder != null &&
                            d.RadiologyOrder.AppointmentDate >= startDate &&
                            d.RadiologyOrder.AppointmentDate <= endDate)

                        || (d.Admission != null &&
                            d.Admission.AdmissionDate >= startDate &&
                            d.Admission.AdmissionDate <= endDate)
                    )
                })
            .Where(x => x.Count > 0).OrderByDescending(x => x.Count).Take(6).ToDictionaryAsync(
                x => x.ServiceName,
                x => x.Count,
                cancellationToken
                );

        return ApiResponse<Dictionary<string, int>>
            .Success(AppErrors.Success, result);
    }

    public async Task<ApiResponse<IReadOnlyList<TopDoctorMetric>>>GetTopDoctorsForMonthAsync(string? month, CancellationToken cancellationToken = default)
    {
        if (!TryParseMonth(month, out var parsedMonth))
            return ApiResponse<IReadOnlyList<TopDoctorMetric>>
                .Failure(AppErrors.TransactionFailed);

        var startDate = new DateTime(parsedMonth.Year, parsedMonth.Month, 1);
        var endDate = startDate.AddMonths(1).AddTicks(-1);
        var weeks = GetWeeks(parsedMonth);

        var appointmentActivities = await _unitOfWork.Repository<Appointment>()
            .Query(a =>
                a.DoctorId != null &&
                a.AppointmentDate.HasValue &&
                a.AppointmentDate.Value >= startDate &&
                a.AppointmentDate.Value <= endDate &&
                a.Status == AppointmentStatus.Completed)
            .Select(a => new DoctorActivityRow
            {
                DoctorId = a.DoctorId!.Value,
                DoctorName = a.Doctor!.FullName,
                ActivityDate = a.AppointmentDate!.Value
            })
            .ToListAsync(cancellationToken);

        var labActivities = await _unitOfWork.Repository<LabOrder>()
            .Query(l =>
                l.AssignedTechnicianId != null &&
                l.AppointmentDate.HasValue &&
                l.AppointmentDate.Value >= startDate &&
                l.AppointmentDate.Value <= endDate)
            .Select(l => new DoctorActivityRow
            {
                DoctorId = l.AssignedTechnicianId!.Value,
                DoctorName = l.AssignedTechnician!.FullName,
                ActivityDate = l.AppointmentDate!.Value
            })
            .ToListAsync(cancellationToken);

        var radiologyActivities = await _unitOfWork.Repository<RadiologyOrder>()
            .Query(r =>
                r.AssignedTechnicianId != null &&
                r.AppointmentDate.HasValue &&
                r.AppointmentDate.Value >= startDate &&
                r.AppointmentDate.Value <= endDate)
            .Select(r => new DoctorActivityRow
            {
                DoctorId = r.AssignedTechnicianId!.Value,
                DoctorName = r.AssignedTechnician!.FullName,
                ActivityDate = r.AppointmentDate!.Value
            })
            .ToListAsync(cancellationToken);
        var admissionActivities = await _unitOfWork.Repository<Admission>()
            .Query(a =>
                a.DoctorId != null &&
                a.AdmissionDate >= startDate &&
                a.AdmissionDate <= endDate)
            .Select(a => new DoctorActivityRow
            {
                DoctorId = a.DoctorId!.Value,
                DoctorName = a.Doctor!.FullName,
                ActivityDate = a.AdmissionDate
            })
            .ToListAsync(cancellationToken);

        var allActivities = appointmentActivities
            .Concat(labActivities)
            .Concat(radiologyActivities)
            .Concat(admissionActivities);

        var result = allActivities
            .GroupBy(x => new { x.DoctorId, x.DoctorName })
            .Select(g => new TopDoctorMetric
            {
                DoctorId = g.Key.DoctorId,
                DoctorName = g.Key.DoctorName,
                WeeklyActivityCounts = weeks.ToDictionary(
                    w => w.Key,
                    w => g.Count(x =>
                        x.ActivityDate >= w.Value.Start &&
                        x.ActivityDate <= w.Value.End)
                ),
                TotalActivityCount = g.Count()
            })
            .OrderByDescending(x => x.TotalActivityCount)
            .Take(5)
            .ToList();

        return ApiResponse<IReadOnlyList<TopDoctorMetric>>
            .Success(AppErrors.Success, result);
    }


    // Helpers
    private static bool TryParseMonth(string? month, out DateTime result)
    {
        if (string.IsNullOrWhiteSpace(month))
        {
            result = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            return true;
        }

        return DateTime.TryParseExact(
            month,
            "MMMM",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out result);
    }
    private static Dictionary<string, (DateTime Start, DateTime End)> GetWeeks(DateTime month)
    {
        var start = new DateTime(month.Year, month.Month, 1);
        return new Dictionary<string, (DateTime, DateTime)>
        {
            ["Week 1"] = (start, start.AddDays(6)),
            ["Week 2"] = (start.AddDays(7), start.AddDays(13)),
            ["Week 3"] = (start.AddDays(14), start.AddDays(20)),
            ["Week 4"] = (start.AddDays(21), start.AddMonths(1).AddTicks(-1))
        };
    }

    public async Task<ApiResponse<DashboardOverviewResponse>>GetDashboardOverviewAsync(string? month, CancellationToken cancellationToken)
    {
        var metrics = await GetDashboardMetricsAsync(month, cancellationToken);
        var topDoctors = await GetTopDoctorsForMonthAsync(month, cancellationToken);
        var services = await GetAppointmentCountsByMedicalServiceAsync(month , cancellationToken);

        return ApiResponse<DashboardOverviewResponse>.Success(AppErrors.Success,
        new DashboardOverviewResponse
        {
            Metrics = metrics.Result!,
            TopDoctors = topDoctors.Result!,
            AppointmentsByService = services.Result!
        });
    }
}
