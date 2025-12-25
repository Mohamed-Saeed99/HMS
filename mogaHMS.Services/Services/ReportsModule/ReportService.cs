using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Interfaces.Appointments;
using mogaHMS.Domain.Interfaces.EncGenerator;
using mogaHMS.Domain.Interfaces.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ReportsModule;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReportService> _logger;
    public ReportService(IUnitOfWork unitOfWork, ILogger<ReportService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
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

            if (request.DoctorId.HasValue)
                query = query.Where(x => x.Encounter != null && x.Encounter.DoctorId == request.DoctorId.Value);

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
                    e.StartDate >= fromDate &&
                    e.StartDate <= toDate &&
                    !e.IsDeleted);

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

            var patientIds = encountersInPeriod
                .Select(e => e.PatientId)
                .Distinct()
                .ToList();

            var firstEncounters = await _unitOfWork.Repository<Encounter>()
                .Query(e => patientIds.Contains(e.PatientId))
                .GroupBy(e => e.PatientId)
                .Select(g => new
                {
                    PatientId = g.Key,
                    FirstVisitDate = g.Min(x => x.StartDate)
                })
                .ToListAsync(cancellationToken);

            int newPatients = firstEncounters
                .Count(x =>
                    x.FirstVisitDate >= fromDate &&
                    x.FirstVisitDate <= toDate);

            int totalPatients = patientIds.Count;
            int returningPatients = totalPatients - newPatients;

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
                .GroupBy(x => x.ServiceDate.Date)
                .Select(g =>
                {
                    var dayEncounters = encounters
                        .Where(e => e.StartDate.Date == g.Key)
                        .Select(e => e.PatientId)
                        .Distinct()
                        .Count();

                    return new TrendReportPoint
                    {
                        PeriodDate = g.Key,
                        ServicesCount = g.Count(),
                        PatientsCount = dayEncounters,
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

    public async Task<ApiResponse<PerformanceReportResponse>>GetPerformanceReportAsync( GetPerformanceReportRequest request, CancellationToken cancellationToken = default)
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

            if (request.Target == PerformanceTarget.Doctor)
            {
                var grouped = serviceDetails
                    .Where(x => x.Encounter?.DoctorId != null)
                    .GroupBy(x => x.Encounter!.DoctorId!.Value);

                foreach (var g in grouped)
                {
                    var doctorId = g.Key;

                    var doctor = await _unitOfWork.Repository<Doctor>()
                        .GetByIdAsync(doctorId, cancellationToken);

                    if (doctor == null) continue;

                    var totalServices = g.Count();

                    var totalPatients = g
                        .Select(ResolvePatientId)
                        .Where(x => x.HasValue)
                        .Distinct()
                        .Count();

                    var totalRevenue =
                        g.Sum(x => x.MedicalService?.Price ?? 0);

                    var revenuePerService =
                        totalServices == 0 ? 0 : totalRevenue / totalServices;

                    var revenuePerPatient =
                        totalPatients == 0 ? 0 : totalRevenue / totalPatients;

                    var level = CalculatePerformanceLevel(
                        totalServices,
                        revenuePerService,
                        totalPatients);

                    response.Items.Add(new PerformanceItem
                    {
                        Id = doctor.Id,
                        Name = doctor.FullName,

                        TotalServices = totalServices,
                        TotalPatients = totalPatients,

                        TotalRevenue = totalRevenue,
                        RevenuePerService = revenuePerService,
                        RevenuePerPatient = revenuePerPatient,

                        Level = level
                    });
                }
            }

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
                    var departmentId = g.Key;

                    var department = await _unitOfWork.Repository<Department>()
                        .GetByIdAsync(departmentId, cancellationToken);

                    if (department == null) continue;

                    var totalServices = g.Count();

                    var totalPatients = g
                        .Select(ResolvePatientId)
                        .Where(x => x.HasValue)
                        .Distinct()
                        .Count();

                    var totalRevenue =
                        g.Sum(x => x.MedicalService?.Price ?? 0);

                    var revenuePerService =
                        totalServices == 0 ? 0 : totalRevenue / totalServices;

                    var revenuePerPatient =
                        totalPatients == 0 ? 0 : totalRevenue / totalPatients;

                    var level = CalculatePerformanceLevel(
                        totalServices,
                        revenuePerService,
                        totalPatients);

                    response.Items.Add(new PerformanceItem
                    {
                        Id = department.Id,
                        Name = department.Name,

                        TotalServices = totalServices,
                        TotalPatients = totalPatients,

                        TotalRevenue = totalRevenue,
                        RevenuePerService = revenuePerService,
                        RevenuePerPatient = revenuePerPatient,

                        Level = level
                    });
                }
            }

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

                if (low.RevenuePerService < 200)
                {
                    response.Insights.Add(new PerformanceInsight
                    {
                        Title = "أداء يحتاج مراجعة",
                        Description =
                            $"{low.Name} يسجل متوسط إيراد منخفض لكل خدمة ({low.RevenuePerService:n0} ج.م).",
                        Level = InsightType.Warning
                    });
                }
            }
            else if (response.Items.Count == 1)
            {
                var only = response.Items.First();

                response.Insights.Add(new PerformanceInsight
                {
                    Title = "نظرة عامة",
                    Description =
                        $"تم تحليل أداء {only.Name} فقط خلال الفترة المحددة، بإجمالي {only.TotalServices} خدمة ومتوسط إيراد {only.RevenuePerService:n0} ج.م.",
                    Level = InsightType.Info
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
                        $"متوسط الإيراد لكل خدمة في المستشفى خلال الفترة هو {avgRevenue:n0} ج.م.",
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

    // Helpers
    private static PerformanceLevel CalculatePerformanceLevel(int totalServices, decimal revenuePerService, int totalPatients)
    {
        if (totalServices >= 20 && revenuePerService >= 300 && totalPatients >= 10)
            return PerformanceLevel.High;

        if (totalServices >= 10 && revenuePerService >= 200)
            return PerformanceLevel.Medium;

        return PerformanceLevel.Low;
    }


}
