using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Reports;
using mogaHMS.Domain.Interfaces.Settings;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ReportsModule;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReportService> _logger;
    private readonly ISettingsService _settingsService;
    public ReportService(IUnitOfWork unitOfWork, ILogger<ReportService> logger , ISettingsService settingsService)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _settingsService = settingsService;
    }


    public async Task<ApiResponse<List<MedicalServiceReportResult>>> GetMedicalServicesReportAsync( GetMedicalServicesReportRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            IQueryable<MedicalServiceDetail> query =_unitOfWork.Repository<MedicalServiceDetail>().Query(x =>
                        !x.IsDeleted &&
                        x.ServiceDate >= fromDate &&
                        x.ServiceDate <= toDate
            );

            if (request.DepartmentId.HasValue)
                query = query.Where(x => x.MedicalService.DepartmentId == request.DepartmentId.Value);

            //if (request.DoctorId.HasValue)
            //    query = query.Where(x => x.Encounter != null && x.Encounter.DoctorId == request.DoctorId.Value);

            if (request.ServiceType.HasValue)
                query = query.Where(x => x.MedicalService.Scope == request.ServiceType.Value);

            query = query.Include(x => x.MedicalService).ThenInclude(ms => ms.Department).Include(x => x.Encounter);

            var services = await query.ToListAsync(cancellationToken);

            var result = services.GroupBy(x => x.MedicalServiceId).Select(g =>
                {
                    var service = g.First().MedicalService;

                    var totalCount = g.Count();
                    var totalRevenue = g.Sum(x => service.Price ?? 0);
                    var avgPrice = totalCount == 0 ? 0 : totalRevenue / totalCount;

                    return new MedicalServiceReportResult
                    {
                        MedicalServiceId = service.Id,
                        MedicalServiceName = service.Name,
                        ServiceType = service.Scope,
                        DepartmentName = service.Department?.Name ?? string.Empty,
                        TotalCount = totalCount,
                        TotalRevenue = totalRevenue,
                        AveragePrice = avgPrice
                    };
                })
                .OrderByDescending(x => x.TotalRevenue).ToList();

            return ApiResponse<List<MedicalServiceReportResult>>.Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Failed to generate medical services report from {FromDate} to {ToDate}", request.FromDate, request.ToDate);

            return ApiResponse<List<MedicalServiceReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<ServicesByDepartmentReportResult>>>GetServicesByDepartmentReportAsync( GetServicesByDepartmentReportRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            IQueryable<MedicalServiceDetail> serviceQuery =
                _unitOfWork.Repository<MedicalServiceDetail>()
                    .Query(x =>
                        !x.IsDeleted &&
                        x.ServiceDate >= fromDate &&
                        x.ServiceDate <= toDate);

            if (request.ServiceScope.HasValue)
                serviceQuery = serviceQuery.Where(x =>
                    x.MedicalService.Scope == request.ServiceScope.Value);

            serviceQuery = serviceQuery
                .Include(x => x.MedicalService)
                    .ThenInclude(ms => ms.Department);

            var serviceData = await serviceQuery
                .ToListAsync(cancellationToken);

            var materialIssues = await _unitOfWork
                .Repository<MaterialIssuePermission>()
                .Query(p =>
                    !p.IsDeleted &&
                    p.PermissionDate >= fromDate &&
                    p.PermissionDate <= toDate &&
                    (p.Type == MaterialIssueType.DoctorTransfer))
                .Include(p => p.Items)
                .ToListAsync(cancellationToken);

            var doctors = await _unitOfWork.Repository<Doctor>()
                .Query(d => !d.IsDeleted)
                .Select(d => new
                {
                    d.Id,
                    d.DepartmentId
                })
                .ToListAsync(cancellationToken);

            var doctorDepartmentMap = doctors
                .Where(d => d.DepartmentId.HasValue)
                .ToDictionary(d => d.Id, d => d.DepartmentId!.Value);

            var expensesByDepartment = materialIssues
                .Where(p =>
                    p.TargetId.HasValue &&
                    doctorDepartmentMap.ContainsKey(p.TargetId.Value))
                .GroupBy(p =>
                    doctorDepartmentMap[p.TargetId!.Value])
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(p =>
                        p.Items.Sum(i => i.TotalPrice))
                );

            var result = serviceData
                .GroupBy(x => new
                {
                    DepartmentId = x.MedicalService.DepartmentId,
                    DepartmentName = x.MedicalService.Department!.Name
                })
                .Select(g =>
                {
                    var departmentId = g.Key.DepartmentId ?? 0;

                    var totalRevenue = g.Sum(x => x.MedicalService.Price ?? 0);

                    var totalExpenses = expensesByDepartment.ContainsKey(departmentId)
                        ? expensesByDepartment[departmentId]
                        : 0;

                    var netRevenue = totalRevenue - totalExpenses;

                    var profitPercentage = totalRevenue == 0
                        ? 0
                        : (netRevenue / totalRevenue) * 100;

                    return new ServicesByDepartmentReportResult
                    {
                        DepartmentId = departmentId,
                        DepartmentName = g.Key.DepartmentName,

                        TotalServicesCount = g.Count(),

                        TotalRevenue = totalRevenue,
                        TotalExpenses = totalExpenses,

                        NetRevenue = netRevenue,
                        ProfitPercentage = Math.Round(profitPercentage, 2)
                    };
                })
                .OrderByDescending(x => x.NetRevenue)
                .ToList();

            return ApiResponse<List<ServicesByDepartmentReportResult>>
                .Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to generate services by department profit report from {FromDate} to {ToDate}",
                request.FromDate, request.ToDate);

            return ApiResponse<List<ServicesByDepartmentReportResult>>
                .Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<PatientsStatisticsReportResult>> GetPatientsNewAndReturningReportAsync( GetPatientsReportRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var encountersQuery = _unitOfWork.Repository<Encounter>()
                .Query(e =>
                    !e.IsDeleted &&
                    e.StartDate >= fromDate &&
                    e.StartDate <= toDate);

            if (request.EncounterType.HasValue)
                encountersQuery = encountersQuery
                    .Where(e => e.Type == request.EncounterType.Value);

            if (request.DoctorId.HasValue)
                encountersQuery = encountersQuery
                    .Where(e => e.DoctorId == request.DoctorId.Value);

            var encountersInPeriod = await encountersQuery
                .Select(e => new
                {
                    e.PatientId,
                    e.StartDate
                })
                .ToListAsync(cancellationToken);

            if (!encountersInPeriod.Any())
            {
                return ApiResponse<PatientsStatisticsReportResult>.Success(
                    AppErrors.Success,
                    new PatientsStatisticsReportResult());
            }

            var patientsGrouped = encountersInPeriod
                .GroupBy(e => e.PatientId)
                .Select(g => new
                {
                    PatientId = g.Key,
                    VisitsCount = g.Count()
                })
                .ToList();

            int totalPatients = patientsGrouped.Count;

            int returningPatients = patientsGrouped
                .Count(x => x.VisitsCount > 1);

            int newPatients = totalPatients - returningPatients;

            decimal newPercentage = totalPatients == 0
                ? 0
                : Math.Round((decimal)newPatients / totalPatients * 100, 2);

            decimal returningPercentage = totalPatients == 0
                ? 0
                : Math.Round((decimal)returningPatients / totalPatients * 100, 2);

            var result = new PatientsStatisticsReportResult
            {
                TotalPatients = totalPatients,
                NewPatients = newPatients,
                ReturningPatients = returningPatients,
                NewPatientsPercentage = newPercentage,
                ReturningPatientsPercentage = returningPercentage
            };

            return ApiResponse<PatientsStatisticsReportResult>
                .Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to generate patients new/returning report from {FromDate} to {ToDate}",
                request.FromDate, request.ToDate);

            return ApiResponse<PatientsStatisticsReportResult>
                .Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<TrendsReportResponse>>GetTrendsReportAsync( GetTrendsReportRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate.Date;
            var toDate = request.ToDate.Date.AddDays(1).AddTicks(-1);

            IQueryable<MedicalServiceDetail> servicesQuery =
                _unitOfWork.Repository<MedicalServiceDetail>()
                    .Query(x =>
                        x.ServiceDate >= fromDate &&
                        x.ServiceDate <= toDate &&
                        !x.IsDeleted)
                    .Include(x => x.MedicalService);

            if (request.DepartmentId.HasValue)
            {
                servicesQuery = servicesQuery
                    .Where(x => x.MedicalService.DepartmentId == request.DepartmentId.Value);
            }
            var services = await servicesQuery.ToListAsync(cancellationToken);

            var encountersQuery = _unitOfWork.Repository<Encounter>()
                .Query(x =>
                    x.StartDate >= fromDate &&
                    x.StartDate <= toDate &&
                    !x.IsDeleted);

            if (request.DoctorId.HasValue)
                encountersQuery = encountersQuery
                    .Where(x => x.DoctorId == request.DoctorId);

            var encounters = await encountersQuery
                .Select(x => new { x.PatientId, x.StartDate })
                .ToListAsync(cancellationToken);

            var trendData = services
                .GroupBy(x =>
                {
                    var p = ResolvePeriod(x.ServiceDate, request.Period);
                    return p.periodDate;
                })
                .Select(g =>
                {
                    var periodInfo = ResolvePeriod(g.First().ServiceDate, request.Period);

                    var periodEncounters = encounters
                        .Where(e =>
                            ResolvePeriod(e.StartDate, request.Period).periodDate == g.Key)
                        .Select(e => e.PatientId)
                        .Distinct()
                        .Count();

                    return new TrendReportPoint
                    {
                        PeriodDate = g.Key,
                        PeriodLabel = periodInfo.label,

                        ServicesCount = g.Count(),
                        PatientsCount = periodEncounters,
                        TotalRevenue = g.Sum(x => x.MedicalService.Price ?? 0)
                    };
                })
                .OrderBy(x => x.PeriodDate)
                .ToList();


            var totalServices = trendData.Sum(x => x.ServicesCount);
            var totalPatients = encounters.Select(x => x.PatientId).Distinct().Count();
            var totalRevenue = trendData.Sum(x => x.TotalRevenue);

            var daysCount = Math.Max(1, trendData.Count);

            var avgRevenue = totalRevenue / daysCount;
            var avgServices = (decimal)totalServices / daysCount;

            var peakDay = trendData
                .OrderByDescending(x => x.TotalRevenue)
                .FirstOrDefault();

            var summary = new TrendsKpiSummary
            {
                TotalServices = totalServices,
                TotalPatients = totalPatients,
                TotalRevenue = totalRevenue,

                AverageDailyRevenue = Math.Round(avgRevenue, 2),
                AverageServicesPerDay = Math.Round(avgServices, 2),

                PeakDay = peakDay?.PeriodDate ?? fromDate,
                PeakDayRevenue = peakDay?.TotalRevenue ?? 0
            };

            var insights = new List<TrendInsight>();

            if (!trendData.Any())
            {
                insights.Add(new TrendInsight
                {
                    Type = InsightType.Warning,
                    Message = "لا توجد بيانات كافية خلال الفترة المحددة."
                });
            }
            else
            {
                var first = trendData.First().TotalRevenue;
                var last = trendData.Last().TotalRevenue;

                if (last > first)
                    insights.Add(new TrendInsight
                    {
                        Type = InsightType.Positive,
                        Message = "يوجد اتجاه تصاعدي في الإيرادات خلال الفترة المختارة."
                    });
                else if (last < first)
                    insights.Add(new TrendInsight
                    {
                        Type = InsightType.Negative,
                        Message = "يوجد انخفاض ملحوظ في الإيرادات بنهاية الفترة."
                    });
                else
                    insights.Add(new TrendInsight
                    {
                        Type = InsightType.Info,
                        Message = "الإيرادات مستقرة بدون تغيرات واضحة."
                    });

                if (summary.PeakDayRevenue > summary.AverageDailyRevenue * 1.5m)
                    insights.Add(new TrendInsight
                    {
                        Type = InsightType.Positive,
                        Message =
                            $"يوم {summary.PeakDay:yyyy-MM-dd} كان الأعلى نشاطًا بإيراد استثنائي."
                    });

                var lowDays = trendData
                    .Count(x => x.TotalRevenue < summary.AverageDailyRevenue * 0.5m);

                if (lowDays > 0)
                    insights.Add(new TrendInsight
                    {
                        Type = InsightType.Warning,
                        Message =
                            $"تم رصد {lowDays} أيام بنشاط أقل من المتوسط، قد تحتاج لمراجعة التشغيل."
                    });

                if (summary.TotalPatients == 0)
                    insights.Add(new TrendInsight
                    {
                        Type = InsightType.Negative,
                        Message = "لم يتم تسجيل أي مرضى خلال الفترة المختارة."
                    });
                else
                    insights.Add(new TrendInsight
                    {
                        Type = InsightType.Info,
                        Message =
                            $"تم تقديم خدمات لـ {summary.TotalPatients} مريض خلال الفترة."
                    });
            }

            return ApiResponse<TrendsReportResponse>.Success(
                AppErrors.Success,
                new TrendsReportResponse
                {
                    Data = trendData,
                    Summary = summary,
                    Insights = insights
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate trends report");
            return ApiResponse<TrendsReportResponse>
                .Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<PerformanceReportResponse>> GetPerformanceReportAsync( GetPerformanceReportRequest request,CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate.Date;
            var toDate = request.ToDate.Date.AddDays(1).AddTicks(-1);

            var serviceDetails = await _unitOfWork
                .Repository<MedicalServiceDetail>()
                .Query(x =>
                    !x.IsDeleted &&
                    x.ServiceDate >= fromDate &&
                    x.ServiceDate <= toDate)
                .Include(x => x.MedicalService)
                    .ThenInclude(ms => ms.Department)
                .Include(x => x.Encounter)
                .Include(x => x.Appointment)
                .Include(x => x.Admission)
                .ToListAsync(cancellationToken);

            var response = new PerformanceReportResponse();

            static int? ResolvePatientId(MedicalServiceDetail d)
            {
                return d.Encounter?.PatientId
                       ?? d.Appointment?.PatientId
                       ?? d.Admission?.PatientId;
            }

            static int? ResolveDoctorId(MedicalServiceDetail d)
            {
                return d.Encounter?.DoctorId
                       ?? d.Appointment?.DoctorId
                       ?? d.Admission?.DoctorId;
            }

            // ===================== DOCTOR =====================
            if (request.Target == PerformanceTarget.Doctor)
            {
                var grouped = serviceDetails
                    .Select(x => new
                    {
                        Detail = x,
                        DoctorId = ResolveDoctorId(x)
                    })
                    .Where(x => x.DoctorId.HasValue)
                    .GroupBy(x => x.DoctorId!.Value);

                foreach (var g in grouped)
                {
                    var doctor = await _unitOfWork.Repository<Doctor>()
                        .GetByIdAsync(g.Key, cancellationToken);

                    if (doctor == null) continue;

                    var details = g.Select(x => x.Detail).ToList();

                    var totalServices = details.Count;

                    var totalPatients = details
                        .Select(ResolvePatientId)
                        .Where(x => x.HasValue)
                        .Distinct()
                        .Count();

                    var totalRevenue =
                        details.Sum(x => x.MedicalService?.Price ?? 0);

                    var revenuePerService =
                        totalServices == 0 ? 0 : totalRevenue / totalServices;

                    var revenuePerPatient =
                        totalPatients == 0 ? 0 : totalRevenue / totalPatients;

                    response.Items.Add(new PerformanceItem
                    {
                        Id = doctor.Id,
                        Name = doctor.FullName,

                        TotalServices = totalServices,
                        TotalPatients = totalPatients,

                        TotalRevenue = totalRevenue,
                        RevenuePerService = revenuePerService,
                        RevenuePerPatient = revenuePerPatient
                    });
                }
            }

            // ===================== DEPARTMENT =====================
            if (request.Target == PerformanceTarget.Department)
            {
                var grouped = serviceDetails
                    .Where(x =>
                        x.MedicalService?.DepartmentId != null &&
                        (!request.DepartmentId.HasValue ||
                         x.MedicalService.DepartmentId == request.DepartmentId))
                    .GroupBy(x => x.MedicalService!.DepartmentId!.Value);

                foreach (var g in grouped)
                {
                    var department = await _unitOfWork.Repository<Department>()
                        .GetByIdAsync(g.Key, cancellationToken);

                    if (department == null) continue;

                    var details = g.ToList();

                    var totalServices = details.Count;

                    var totalPatients = details
                        .Select(ResolvePatientId)
                        .Where(x => x.HasValue)
                        .Distinct()
                        .Count();

                    var totalRevenue =
                        details.Sum(x => x.MedicalService?.Price ?? 0);

                    var revenuePerService =
                        totalServices == 0 ? 0 : totalRevenue / totalServices;

                    var revenuePerPatient =
                        totalPatients == 0 ? 0 : totalRevenue / totalPatients;

                    response.Items.Add(new PerformanceItem
                    {
                        Id = department.Id,
                        Name = department.Name,

                        TotalServices = totalServices,
                        TotalPatients = totalPatients,

                        TotalRevenue = totalRevenue,
                        RevenuePerService = revenuePerService,
                        RevenuePerPatient = revenuePerPatient
                    });
                }
            }

            // ===================== LEVEL (SMART) =====================
            CalculatePerformanceLevel(response.Items);

            // ===================== INSIGHTS =====================
            if (response.Items.Count > 1)
            {
                var top = response.Items
                    .OrderByDescending(x => x.RevenuePerService)
                    .First();

                var low = response.Items
                    .OrderBy(x => x.RevenuePerService)
                    .First();

                response.Insights.Add(new PerformanceInsight
                {
                    Title = "أفضل أداء",
                    Description =
                        $"{top.Name} يحقق أعلى متوسط إيراد لكل خدمة ({top.RevenuePerService:n0} ج.م).",
                    Level = InsightType.Positive
                });

                response.Insights.Add(new PerformanceInsight
                {
                    Title = "أداء أقل من المتوسط",
                    Description =
                        $"{low.Name} يسجل أقل متوسط إيراد لكل خدمة ({low.RevenuePerService:n0} ج.م).",
                    Level = InsightType.Warning
                });
            }

            if (response.Items.Any())
            {
                var avgRevenue =
                    response.Items.Average(x => x.RevenuePerService);

                response.Insights.Add(new PerformanceInsight
                {
                    Title = "المتوسط العام",
                    Description =
                        $"متوسط الإيراد لكل خدمة خلال الفترة هو {avgRevenue:n0} ج.م.",
                    Level = InsightType.Info
                });
            }

            return ApiResponse<PerformanceReportResponse>
                .Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate performance report");
            return ApiResponse<PerformanceReportResponse>
                .Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<ExecutiveReportResponse>>GetExecutiveReportAsync(GetExecutiveReportRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate.Date;
            var toDate = request.ToDate.Date.AddDays(1).AddTicks(-1);

            var totalRevenue = await _unitOfWork
                .Repository<MedicalServiceDetail>()
                .Query(x =>
                    !x.IsDeleted &&
                    x.ServiceDate >= fromDate &&
                    x.ServiceDate <= toDate)
                .SumAsync(x => (decimal?)x.MedicalService.Price, cancellationToken)
                ?? 0m;

            var totalExpenses = await _unitOfWork
                .Repository<MaterialIssuePermission>()
                .Query(x =>
                    x.PermissionDate >= fromDate &&
                    x.PermissionDate <= toDate &&
                    x.Type == MaterialIssueType.DoctorTransfer)
                .SelectMany(x => x.Items)
                .SumAsync(x => (decimal?)x.TotalPrice, cancellationToken)
                ?? 0m;

            var netProfit = totalRevenue - totalExpenses;
            if (netProfit < 0) netProfit = 0;

            var totalPatients = await _unitOfWork
                .Repository<Encounter>()
                .Query(x =>
                    x.StartDate >= fromDate &&
                    x.StartDate <= toDate)
                .Select(x => x.PatientId)
                .Distinct()
                .CountAsync(cancellationToken);

            var totalServices = await _unitOfWork
                .Repository<MedicalServiceDetail>()
                .Query(x =>
                    !x.IsDeleted &&
                    x.ServiceDate >= fromDate &&
                    x.ServiceDate <= toDate)
                .CountAsync(cancellationToken);

            string performanceStatus =
                netProfit > 0 && totalRevenue > totalExpenses
                    ? "مستقرة"
                    : "تحتاج تدخل إداري";

            var response = new ExecutiveReportResponse
            {
                Overview = new ExecutiveOverview
                {
                    TotalRevenue = totalRevenue,
                    TotalExpenses = totalExpenses,
                    NetProfit = netProfit,
                    TotalPatients = totalPatients,
                    TotalServices = totalServices,
                    PerformanceStatus = performanceStatus
                }
            };

            if (netProfit <= 0)
            {
                response.Insights.Add(new ExecutiveInsight
                {
                    Title = "خطر ربحي",
                    Message =
                        "المستشفى لم تحقق صافي ربح خلال الفترة المحددة، يُنصح بمراجعة المصروفات التشغيلية.",
                    Level = InsightType.Negative
                });
            }

            if (totalExpenses > totalRevenue * 0.5m)
            {
                response.Insights.Add(new ExecutiveInsight
                {
                    Title = "ارتفاع المصروفات",
                    Message =
                        "المصروفات التشغيلية تجاوزت 50% من إجمالي الإيرادات.",
                    Level = InsightType.Warning
                });
            }

            if (totalPatients < totalServices / 2)
            {
                response.Insights.Add(new ExecutiveInsight
                {
                    Title = "ضغط تشغيلي",
                    Message =
                        "عدد الخدمات المقدمة أعلى من عدد المرضى، مما يشير إلى تكرار خدمات أو ضغط تشغيلي.",
                    Level = InsightType.Info
                });
            }

            if (!response.Insights.Any())
            {
                response.Insights.Add(new ExecutiveInsight
                {
                    Title = "أداء إيجابي",
                    Message =
                        "المؤشرات العامة تشير إلى أداء صحي ومتوازن خلال الفترة.",
                    Level = InsightType.Positive
                });
            }

            return ApiResponse<ExecutiveReportResponse>
                .Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate executive report");
            return ApiResponse<ExecutiveReportResponse>
                .Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<HospitalInsightResponse>>GetHospitalInsightsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = DateTime.MinValue;
            var toDate = DateTime.UtcNow;

            // =============================
            // Fetch base reports
            // =============================
            var executive =
                await GetExecutiveReportAsync(
                    new GetExecutiveReportRequest
                    {
                        FromDate = fromDate,
                        ToDate = toDate
                    },
                    cancellationToken);

            var performance =
                await GetPerformanceReportAsync(
                    new GetPerformanceReportRequest
                    {
                        FromDate = fromDate,
                        ToDate = toDate,
                        Target = PerformanceTarget.Department
                    },
                    cancellationToken);

            var patients =
                await GetPatientsNewAndReturningReportAsync(
                    new GetPatientsReportRequest
                    {
                        FromDate = fromDate,
                        ToDate = toDate
                    },
                    cancellationToken);

            // =============================
            // Null safety
            // =============================
            var overview = executive.Result?.Overview
                ?? throw new Exception("Executive overview is null");

            var performanceItems =
                performance.Result?.Items ?? new List<PerformanceItem>();

            var returningPercentage =
                patients.Result?.ReturningPatientsPercentage ?? 0;

            var totalPatients =
                patients.Result?.TotalPatients ?? 0;

            // =============================
            // Prepare response
            // =============================
            var response = new HospitalInsightResponse
            {
                FromDate = fromDate,
                ToDate = toDate
            };

            // =============================
            // HEALTH SCORE
            // =============================
            response.HealthScore = new HospitalHealthScore
            {
                Financial = CalculateFinancialScore(overview),
                Operational = await CalculateOperationalScoreAsync(performanceItems),
                PatientExperience =
                    CalculatePatientExperienceScore(
                        returningPercentage,
                        totalPatients)
            };

            // INSIGHTS – GROWTH vs LOYALTY
            if (totalPatients <= 50)
            {
                response.Insights.Add(new InsightNote
                {
                    Title = "مرحلة تأسيس المستشفى",
                    Description =
                        "المستشفى في مرحلة تأسيس، ويُعد انخفاض معدل عودة المرضى " +
                        "أمرًا طبيعيًا في هذه المرحلة.",
                    Interpretation =
                        "التركيز الحالي يجب أن يكون على بناء قاعدة مرضى قوية " +
                        "وتقديم خدمة مستقرة تمهيدًا لزيادة معدلات العودة مستقبلًا.",
                    Type = InsightType.Positive
                });
            }

            if (totalPatients > 1000 && returningPercentage < 40)
            {
                response.Timeline.Add(new InsightTimelineItem
                {
                    Title = "نمو متسارع في عدد المرضى",
                    Description =
                        "تشهد المستشفى زيادة واضحة في عدد المرضى الجدد، " +
                        "مما يعكس توسعًا وانتشارًا متزايدًا.",
                    Interpretation =
                        "النمو إيجابي ويشير إلى مرحلة توسع، " +
                        "لكن يلزم تعزيز برامج الاحتفاظ لتحويل المرضى الجدد إلى مترددين.",
                    Type = InsightType.Positive
                });
            }

            if (totalPatients >= 2000 && returningPercentage >= 55)
            {
                response.Timeline.Add(new InsightTimelineItem
                {
                    Title = "نمو مستدام وتجربة مرضى قوية",
                    Description =
                        "تحقق المستشفى توازنًا صحيًا بين زيادة عدد المرضى " +
                        "وارتفاع معدل عودة المرضى.",
                    Interpretation =
                        "يدل ذلك على جودة الخدمة ونضج تشغيلي ملحوظ.",
                    Type = InsightType.Positive
                });
            }

            // =============================
            // RULES ENGINE – ISSUES
            // =============================

            // 1️⃣ Financial issues
            if (response.HealthScore.Financial < 40)
            {
                response.Issues.Add(new DetectedIssue
                {
                    Area = "مالي",
                    Title = "ضعف الربحية",
                    Description =
                        $"مستوى الربحية منخفض ({response.HealthScore.Financial}%).",
                    RootCause =
                        "ارتفاع المصروفات أو ضعف تسعير الخدمات.",
                    Severity = InsightType.Negative,
                    Risk = RiskLevel.Critical,
                    Priority = 1
                });

                response.Recommendations.AddRange(new[]
                {
                new StrategicRecommendation
                {
                    Title = "مراجعة تسعير الخدمات",
                    Action =
                        "تحليل الخدمات الأعلى طلبًا وإعادة تسعيرها تدريجيًا.",
                    ExpectedImpact =
                        "تحسين هامش الربح خلال 2–3 أشهر."
                },
                new StrategicRecommendation
                {
                    Title = "تقليل المصروفات غير المباشرة",
                    Action =
                        "مراجعة بنود الصرف التشغيلية وتقليل الهدر.",
                    ExpectedImpact =
                        "خفض التكاليف بنسبة 10–15%."
                }
            });
            }

            // 2️⃣ Operational issues
            if (response.HealthScore.Operational < 50)
            {
                response.Issues.Add(new DetectedIssue
                {
                    Area = "تشغيلي",
                    Title = "ضعف الكفاءة التشغيلية",
                    Description =
                        $"الكفاءة التشغيلية أقل من المطلوب ({response.HealthScore.Operational}%).",
                    RootCause =
                        "سوء توزيع الموارد أو انخفاض إنتاجية الأقسام.",
                    Severity = InsightType.Warning,
                    Risk = RiskLevel.High,
                    Priority = 2
                });

                response.Recommendations.AddRange(new[]
                {
                new StrategicRecommendation
                {
                    Title = "تحسين توزيع الموارد",
                    Action =
                        "إعادة توزيع الأطباء والمواعيد حسب الطلب الفعلي.",
                    ExpectedImpact =
                        "رفع إنتاجية الأقسام بنسبة 20%."
                },
                new StrategicRecommendation
                {
                    Title = "مراقبة أداء الأقسام",
                    Action =
                        "مراجعة الأقسام ذات الإيراد المنخفض لكل خدمة.",
                    ExpectedImpact =
                        "تحسين الأداء التشغيلي العام."
                }
            });
            }

            // 3️⃣ Patient Experience issues
            // تُعتبر مشكلة حقيقية فقط لو المستشفى صغيرة أو ثابتة
            if (response.HealthScore.PatientExperience < 40 && totalPatients < 1000)
            {
                response.Issues.Add(new DetectedIssue
                {
                    Area = "تجربة المريض",
                    Title = "ضعف تجربة المرضى",
                    Description =
                        $"معدل عودة المرضى منخفض ({response.HealthScore.PatientExperience}%).",
                    RootCause =
                        "غياب المتابعة بعد الزيارة وعدم وجود خطة علاج واضحة.",
                    Severity = InsightType.Warning,
                    Risk = RiskLevel.High,
                    Priority = 1
                });

                response.Recommendations.AddRange(new[]
                {
                new StrategicRecommendation
                {
                    Title = "تفعيل المتابعة بعد الزيارة",
                    Action =
                        "إرسال رسائل أو مكالمات Follow-up خلال 3–5 أيام.",
                    ExpectedImpact =
                        "رفع معدل عودة المرضى بنسبة 10–15%."
                },
                new StrategicRecommendation
                {
                    Title = "تحسين رحلة المريض",
                    Action =
                        "تقليل وقت الانتظار وتحسين تجربة الاستقبال.",
                    ExpectedImpact =
                        "زيادة رضا المرضى والسمعة العامة."
                },
                new StrategicRecommendation
                {
                    Title = "خطط علاج واضحة",
                    Action =
                        "تحديد موعد متابعة تلقائي لكل مريض بعد الزيارة.",
                    ExpectedImpact =
                        "تحويل المرضى الجدد إلى مترددين."
                }
            });

                response.Predictions.Add(new PredictionInsight
                {
                    Title = "خطر فقدان المرضى",
                    Scenario =
                        "في حال استمرار ضعف تجربة المرضى دون تدخل.",
                    ExpectedOutcome =
                        "انخفاض النمو المستقبلي وعدد الزيارات المتكررة.",
                    Risk = RiskLevel.High
                });
            }

            // =============================
            // TIMELINE
            // =============================
            if (response.Issues.Any())
            {
                response.Timeline.Add(new InsightTimelineItem
                {
                    Date = DateTime.UtcNow.AddMonths(-2),
                    Description = "بداية ظهور مؤشرات سلبية في الأداء.",
                    Type = InsightType.Warning
                });

                response.Timeline.Add(new InsightTimelineItem
                {
                    Date = DateTime.UtcNow,
                    Description = "الوضع الحالي يتطلب تدخل إداري.",
                    Type = InsightType.Negative
                });
            }

            // =============================
            // EXECUTIVE SUMMARY
            // =============================
            response.ExecutiveSummary =
                response.HealthScore.OverallLevel switch
                {
                    HealthLevel.Excellent =>
                        "الأداء العام ممتاز والمستشفى تعمل بكفاءة عالية.",
                    HealthLevel.Good =>
                        "الأداء جيد، لكن توجد مجالات تحسين واضحة.",
                    HealthLevel.Weak =>
                        "الأداء العام ضعيف ويحتاج تدخل إداري قريب.",
                    _ =>
                        "الوضع حرج ويتطلب إجراءات تصحيحية فورية."
                };

            if (totalPatients > 1000 && returningPercentage < 40)
            {
                response.ExecutiveSummary +=
                    " المستشفى تمر بمرحلة توسع ونمو في عدد المرضى، " +
                    "ويُنصح بالتركيز على برامج الاحتفاظ وتحسين المتابعة.";
            }

            return ApiResponse<HospitalInsightResponse>
                .Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hospital intelligence engine failed");
            return ApiResponse<HospitalInsightResponse>
                .Failure(AppErrors.TransactionFailed);
        }
    }


    // Helpers
    private static void CalculatePerformanceLevel(List<PerformanceItem> items)
    {
        if (items == null || items.Count == 0)
            return;

        var ordered = items
            .OrderByDescending(x => x.RevenuePerService)
            .ToList();

        var count = ordered.Count;

        for (int i = 0; i < count; i++)
        {
            var percentile = (i + 1) / (decimal)count;

            if (percentile <= 0.25m)
                ordered[i].Level = PerformanceLevel.High;
            else if (percentile <= 0.75m)
                ordered[i].Level = PerformanceLevel.Medium;
            else
                ordered[i].Level = PerformanceLevel.Low;
        }
    }

    private int CalculatePatientExperienceScore(decimal returningPercentage,int totalPatients)
    {
        // Stage 1: New / Small hospital
        if (totalPatients <= 50)
        {
            var baseScore = Math.Clamp((double)returningPercentage, 0, 100);
            var growthBonus = Math.Min(totalPatients * 1.2, 20); 

            return (int)Math.Clamp(baseScore + growthBonus, 0, 100);
        }

        // Stage 2: Medium hospital
        if (totalPatients <= 500)
        {
            var returningScore = Math.Clamp((double)returningPercentage, 0, 100);
            var growthScore = Math.Log10(totalPatients) * 25;

            var finalScore =
                (returningScore * 0.7) +
                (growthScore * 0.3);

            return (int)Math.Clamp(finalScore, 0, 100);
        }

        // Stage 3: Large hospital
        {
            var returningScore = Math.Clamp((double)returningPercentage, 0, 100);
            var growthScore = Math.Log10(totalPatients) * 25;

            var finalScore =
                (returningScore * 0.6) +
                (growthScore * 0.4);

            return (int)Math.Clamp(finalScore, 0, 100);
        }
    }

    private async Task<int> CalculateOperationalScoreAsync(
        List<PerformanceItem> items,
        CancellationToken cancellationToken = default)
    {
        if (items == null || !items.Any())
            return 0;

        var avgRevenuePerService = items.Average(x => x.RevenuePerService);

        var settingsResult = await _settingsService.GetAsync(cancellationToken);

        if (!settingsResult.IsSuccess || settingsResult.Result?.Benchmark <= 0)
            return 0;

        var benchmark = settingsResult.Result.Benchmark;

        var score = (avgRevenuePerService / benchmark) * 100;

        return (int)Math.Clamp(score, 0, 100);
    }


    private int CalculateFinancialScore(ExecutiveOverview overview)
    {
        if (overview.TotalRevenue <= 0)
            return 0;

        var profitMargin = overview.NetProfit / overview.TotalRevenue;

        var score = profitMargin * 100;

        return (int)Math.Clamp(score, 0, 100);
    }
    static DateTime ResolvePeriodDate(DateTime date, TrendPeriod period)
    {
        return period switch
        {
            TrendPeriod.Daily => date.Date,

            TrendPeriod.Weekly =>
                date.Date.AddDays(-(int)date.DayOfWeek), 

            TrendPeriod.Monthly =>
                new DateTime(date.Year, date.Month, 1),

            _ => date.Date
        };
    }
    static (DateTime periodDate, string label) ResolvePeriod( DateTime date,TrendPeriod period)
    {
        return period switch
        {
            TrendPeriod.Daily => (
                date.Date,
                date.ToString("yyyy-MM-dd")
            ),

            TrendPeriod.Weekly =>
            (
                date.Date.AddDays(-(int)date.DayOfWeek),
                $"الأسبوع {ISOWeek.GetWeekOfYear(date)} - {date.Year}"
            ),

            TrendPeriod.Monthly =>
            (
                new DateTime(date.Year, date.Month, 1),
                $"{date:MMMM yyyy}"
            ),

            _ => (date.Date, date.ToShortDateString())
        };
    }


}
