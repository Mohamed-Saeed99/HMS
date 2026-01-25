using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports;

public class GetMedicalServicesReportRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public int? DepartmentId { get; set; }

    public MedicalServiceScope? ServiceType { get; set; }

    public PaymentMethodType? PaymentMethod { get; set; }
}

public class MedicalServiceReportResult
{
    public int MedicalServiceId { get; set; }
    public string MedicalServiceName { get; set; } = string.Empty;

    public MedicalServiceScope? ServiceType { get; set; }
    public string DepartmentName { get; set; } = string.Empty;

    public int? TotalCount { get; set; }
    public decimal? TotalRevenue { get; set; }
    public decimal? AveragePrice { get; set; }
}

public class GetServicesByDepartmentReportRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public MedicalServiceScope? ServiceScope { get; set; }
}
public class ServicesByDepartmentReportResult
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;

    public int TotalServicesCount { get; set; }

    public decimal TotalRevenue { get; set; }
    public decimal TotalExpenses { get; set; }

    public decimal NetRevenue { get; set; }
    public decimal ProfitPercentage { get; set; }
}
public class GetPatientsReportRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public EncounterType? EncounterType { get; set; }
    public int? DoctorId { get; set; }
}


public class PatientsStatisticsReportResult
{
    public int TotalPatients { get; set; }

    public int NewPatients { get; set; }
    public int ReturningPatients { get; set; }

    public decimal NewPatientsPercentage { get; set; }
    public decimal ReturningPatientsPercentage { get; set; }
}

public class GetTrendsReportRequest
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }

    public TrendPeriod Period { get; set; }

    public int? DepartmentId { get; set; }
    public int? DoctorId { get; set; }
}

public enum TrendPeriod
{
    Daily,
    Weekly,
    Monthly
}

public class TrendsReportResponse
{
    public List<TrendReportPoint> Data { get; set; } = new();

    public TrendsKpiSummary Summary { get; set; } = new();

    public List<TrendInsight> Insights { get; set; } = new();
}
public class TrendReportPoint
{
    public DateTime PeriodDate { get; set; }
    public string PeriodLabel { get; set; }
    public int ServicesCount { get; set; }
    public int PatientsCount { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class TrendsKpiSummary
{
    public int TotalServices { get; set; }
    public int TotalPatients { get; set; }
    public decimal TotalRevenue { get; set; }

    public decimal AverageDailyRevenue { get; set; }
    public decimal AverageServicesPerDay { get; set; }

    public DateTime PeakDay { get; set; }
    public decimal PeakDayRevenue { get; set; }
}
public class TrendInsight
{
    public InsightType Type { get; set; }
    public string Message { get; set; } = string.Empty;
}
public enum InsightType
{
    Positive,
    Warning,
    Negative,
    Info 
}

public class GetPerformanceReportRequest
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }

    public PerformanceTarget Target { get; set; }

    public int? DepartmentId { get; set; }
    public int? DoctorId { get; set; }
}

public enum PerformanceTarget
{
    Doctor,
    Department
}
public class PerformanceReportResponse
{
    public List<PerformanceItem> Items { get; set; } = new();
    public List<PerformanceInsight> Insights { get; set; } = new();
}
public class PerformanceItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int TotalServices { get; set; }
    public int TotalPatients { get; set; }

    public decimal TotalRevenue { get; set; }

    public decimal RevenuePerService { get; set; }
    public decimal RevenuePerPatient { get; set; }

    public PerformanceLevel Level { get; set; }
}
public enum PerformanceLevel
{
    High,
    Medium,
    Low
}
public class PerformanceInsight
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public InsightType Level { get; set; }
}

public class GetExecutiveReportRequest
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}

public class ExecutiveReportResponse
{
    public ExecutiveOverview Overview { get; set; } = new();
    public List<ExecutiveInsight> Insights { get; set; } = new();
}
public class ExecutiveOverview
{
    public decimal TotalRevenue { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit { get; set; }

    public int TotalPatients { get; set; }
    public int TotalServices { get; set; }

    public string PerformanceStatus { get; set; } = string.Empty;
}
public class ExecutiveInsight
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public InsightType Level { get; set; }
}

public class HospitalInsightResponse
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }

    public HospitalHealthScore HealthScore { get; set; }

    public List<DetectedIssue> Issues { get; set; } = new();
    public List<StrategicRecommendation> Recommendations { get; set; } = new();

    public List<InsightNote> Insights { get; set; } = new();

    public List<InsightTimelineItem> Timeline { get; set; } = new();

    public List<PredictionInsight> Predictions { get; set; } = new();

    public string ExecutiveSummary { get; set; }
}

public class DetectedIssue
{
    public string Area { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string RootCause { get; set; }

    public InsightType Severity { get; set; }
    public RiskLevel Risk { get; set; }

    public int Priority { get; set; }
}

public class StrategicRecommendation
{
    public string Title { get; set; }
    public string Action { get; set; }
    public string ExpectedImpact { get; set; }
}

public class HospitalHealthScore
{
    public int Financial { get; set; }
    public int Operational { get; set; }
    public int PatientExperience { get; set; }

    public int Overall =>
        (Financial + Operational + PatientExperience) / 3;

    public HealthLevel OverallLevel =>
        Overall switch
        {
            < 40 => HealthLevel.Critical,
            < 60 => HealthLevel.Weak,
            < 80 => HealthLevel.Good,
            _ => HealthLevel.Excellent
        };
}

public enum HealthLevel
{
    Critical,   // 0 – 39
    Weak,       // 40 – 59
    Good,       // 60 – 79
    Excellent   // 80 – 100
}
public enum RiskLevel
{
    Low,
    Medium,
    High,
    Critical
}
public class InsightTimelineItem
{
    public DateTime Date { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Interpretation { get; set; }
    public InsightType Type { get; set; }
}
public class PredictionInsight
{
    public string Title { get; set; }
    public string Scenario { get; set; }
    public string ExpectedOutcome { get; set; }
    public RiskLevel Risk { get; set; }
}

public class InsightNote
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Interpretation { get; set; }

    public InsightType Type { get; set; }
}

