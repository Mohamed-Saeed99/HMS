using mogaHMS.Domain.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities
{
    [Table("EmployeeSalaries", Schema = SchemaNames.HR)]
    public class EmployeeSalary : BaseEntity
    {
        public int StaffId { get; set; }
        public int EmployeeCode { get; set; }
        public DateTime Date { get; set; }

        [MaxLength(250)]
        public string? VisaCode { get; set; }
        [MaxLength(500)]
        public string? Name { get; set; }
        public double BasicSalary { get; set; }
        public double DailyRate { get; set; }
        public int AttendanceDays { get; set; }
        public double Total { get; set; }
        public double Insurance { get; set; }
        public double NetSalary { get; set; }
        public double Taxes { get; set; }
        public double Advances { get; set; }
        public double AmountDue { get; set; }
    }
}
