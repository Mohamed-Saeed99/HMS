using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Patients;

public class PatientListResponse
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string? Phone { get; set; }
    public string? NationalId { get; set; }

    public string? Gender { get; set; }
    public string? Status { get; set; }

    public DateOnly? DateOfBirth { get; set; }
    public DateTime CreatedOn { get; set; }
}
public class PatientDetailsResponse
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string ? NationalId { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Status { get; set; }
    public string? Nation { get; set; }
    public string? InsuranceCompany { get; set; }
    public string? InsuranceCategory { get; set; }

    public DateTime CreatedOn { get; set; }
    public ApplicationUser? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
}
public class PatientByPhoneResponse
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? NationalId { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Status { get; set; }
    public string? Address { get; set; }
}

public class PatientMedicalTimelineResponse
{
    public IReadOnlyList<PatientTimelineItemResponse> Items { get; set; }
        = new List<PatientTimelineItemResponse>();
}

public class PatientTimelineItemResponse
{
    public DateTime Date { get; set; }
    public string Type { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;
    public string? Status { get; set; }

    public string? DoctorName { get; set; }

    public string? Diagnosis { get; set; }
    public string? Recommendations { get; set; }

    public IReadOnlyList<TimelineAttachmentResponse> Attachments { get; set; }
        = new List<TimelineAttachmentResponse>();
}

public class TimelineAttachmentResponse
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
}


public class PatientSummaryResponse
{
    public int TotalPatients { get; set; }
    public int Outpatients { get; set; }
    public int Inpatients { get; set; }
    public int EmergencyToday { get; set; }
    public int LabOrdersToday { get; set; }
    public int RadiologyOrdersToday { get; set; }
}
