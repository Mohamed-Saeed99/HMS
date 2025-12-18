using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Dashboard
{
    public class DashboardMetricsResponse
    {
        public decimal BedOccupancyRate { get; set; }
        public int ActiveDoctors { get; set; }
        public int CurrentPatients { get; set; }
        public int AppointmentsCount { get; set; }

        public decimal CompletedAppointmentsRate { get; set; }

        public Dictionary<string, int> CurrentMonthAppointments { get; set; } = new();
        public Dictionary<string, int> PreviousMonthAppointments { get; set; } = new();
    }


    public class WeeklyTopDoctorMetrics
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public IReadOnlyList<TopDoctorMetric> TopDoctors { get; set; } = [];
    }
    public class DoctorActivityRow
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime ActivityDate { get; set; }
    }

    public class TopDoctorMetric
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;

        public Dictionary<string, int> WeeklyActivityCounts { get; set; } = new();

        public int TotalActivityCount { get; set; }
    }

    public class DashboardOverviewResponse
    {
        public DashboardMetricsResponse Metrics { get; set; } = default!;

        public IReadOnlyList<TopDoctorMetric> TopDoctors { get; set; } = [];

        public Dictionary<string, int> AppointmentsByService { get; set; } = new();
    }

}
