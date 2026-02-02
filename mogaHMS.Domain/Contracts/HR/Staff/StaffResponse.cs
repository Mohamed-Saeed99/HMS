using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.HR.Staff
{
    public class StaffResponse : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime? HireDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? NationalId { get; set; }
        public string? AvatarPath { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Address { get; set; }
        public string Gender { get; set; }
        public string? Notes { get; set; }
        public string UserId { get; set; }

        public List<string> AttachmentsUrls { get; set; } = new List<string>();

        public int? JobTitleId { get; set; }
        public string? JobTitleName { get; set; }
        public string? JobType { get; set; }
        public string? JobTypeName { get; set; }
        public int? JobLevelId { get; set; }
        public string? JobLevelName { get; set; }
        public int? JobDepartmentId { get; set; }
        public string? JobDepartmentName { get; set; }

        public int? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? VisaCode { get; set; }
        public decimal Allowances { get; set; } // البدلات

        public decimal? BasicSalary { get; set; }
        public int? Tax { get; set; }
        public int? Insurance { get; set; }
        public int? AnnualDays { get; set; }
        public bool IsAuthorized { get; set; }

        public decimal? NetSalary { get; set; }
        public decimal? Deductions { get; set; }
        public DateOnly BirthDate { get; set; }

        public double? Rate { get; set; }

        public DateTime? ResignationDate { get; set; }
    }

}
