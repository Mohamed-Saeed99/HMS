import { Component } from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { PdfService } from '../../../../Services/HMS/pdf.service';
import { ReportService } from '../../../../Services/HMS/report.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
declare var bootstrap: any;

@Component({
  selector: 'app-hr-reports',
  templateUrl: './hr-reports.component.html',
  styleUrl: './hr-reports.component.css',
})
export class HrReportsComponent {
  // Attendance
  selectedMonth: number | null = null;
  selectedYear: number | null = null;
  attendanceReport: any[] = [];
  monthsList = Array.from({ length: 12 }, (_, i) => i + 1);
  yearsList = Array.from({ length: 5 }, (_, i) => new Date().getFullYear() - i);
  // emps
  selectedSalariesMonth!: number;
  selectedSalariesYear!: number;
  employees: any[] = [];
  //Insurance and Tax
  employeeInsuranceTax: any[] = [];

  // employee ratings report
  employeeRatings: any[] = [];

  //vacations report
  employeeVacations: any[] = [];
  employeeName: string = '';
  employeesList: any[] = [];
  selectedEmployeeName: string = '';

  //punishments report
  employeePunishments: any[] = [];

  //Employee turnover report
  employeeTurnoverReport: any = {
    employees: [],
    totalEmployees: 0,
    resignedEmployees: 0,
    turnoverRate: 0,
  };

  constructor(
    private fb: FormBuilder,
    private reportService: ReportService,
    private HrService: StaffService,
    private messageService: MessageService,
    private pdfService: PdfService
  ) {}

  // attendance report modal
  openAttendanceReportModal() {
    const modal = new bootstrap.Modal(
      document.getElementById('attendanceReportModal')
    );
    modal.show();
  }

  // load attendance by month/year
  loadAttendanceReport() {
    if (!this.selectedMonth || !this.selectedYear) return;

    this.reportService
      .getAttendanceReport(this.selectedMonth, this.selectedYear)
      .subscribe({
        next: (data) => {
          console.log(
            `📋 Attendance Report for ${this.selectedMonth}/${this.selectedYear}:`,
            data
          );
          this.attendanceReport = data;
        },
        error: (err) => {
          console.error('Error loading attendance report', err);
        },
      });
  }
  //Salaries
  loadMonthlySalaries() {
    if (!this.selectedSalariesMonth || !this.selectedSalariesYear) {
      console.warn('⚠️ Please select month and year before loading salaries.');
      return;
    }

    this.reportService
      .getEmployeeSalariesReport(
        this.selectedSalariesMonth,
        this.selectedSalariesYear
      )
      .subscribe({
        next: (data) => {
          console.log(
            `💰 Employee Salaries Report for ${this.selectedSalariesMonth}/${this.selectedSalariesYear}:`,
            data
          );
          this.employees = data;
        },
        error: (err) => {
          console.error('Error loading salaries report', err);
        },
      });
  }

  // Insurance and Tax

  openInsuranceTaxReport() {
    this.reportService.getEmployeeInsuranceTaxReport().subscribe({
      next: (data) => {
        console.log('🧾 Insurance & Tax Report:', data);
        this.employeeInsuranceTax = data;

        const modal = new bootstrap.Modal(
          document.getElementById('insuranceTaxModal')
        );
        modal.show();
      },
      error: (err) => {
        console.error('Error loading insurance/tax report', err);
      },
    });
  }

  getTotalsByDepartment() {
    const totals: { [dept: string]: { insurance: number; tax: number } } = {};

    this.employeeInsuranceTax.forEach((emp) => {
      const dept = emp.department || 'غير محدد';
      if (!totals[dept]) {
        totals[dept] = { insurance: 0, tax: 0 };
      }
      totals[dept].insurance += emp.insuranceValue || 0;
      totals[dept].tax += emp.taxValue || 0;
    });

    return totals;
  }

  getTotalInsuranceValue() {
    return this.employeeInsuranceTax.reduce(
      (sum, emp) => sum + (emp.insuranceValue || 0),
      0
    );
  }

  getTotalTaxValue() {
    return this.employeeInsuranceTax.reduce(
      (sum, emp) => sum + (emp.taxValue || 0),
      0
    );
  }

  getTotalNetSalary() {
    return this.employees.reduce((sum, emp) => sum + (emp.netSalary || 0), 0);
  }

  getDepartmentTotals() {
    const departmentTotals: { [key: string]: number } = {};

    this.employees.forEach((emp) => {
      const dept = emp.department || 'غير محدد';
      if (!departmentTotals[dept]) {
        departmentTotals[dept] = 0;
      }
      departmentTotals[dept] += emp.netSalary || 0;
    });

    return Object.entries(departmentTotals).map(([department, total]) => ({
      department,
      total,
    }));
  }

  //Rating
  getemployeeRatings() {
    this.reportService.getEmployeeRatingsReport().subscribe({
      next: (data: any) => {
        this.employeeRatings = data;
        console.log('Employee Ratings:', this.employeeRatings);
        console.log(data);
      },
      error: (err) => {
        console.error('Error loading employee ratings', err);
      },
    });
  }
  getAverageRateByDepartment() {
    if (!this.employeeRatings || !this.employeeRatings.length) return {};

    const deptRatings: { [key: string]: { total: number; count: number } } = {};

    this.employeeRatings.forEach((emp: any) => {
      if (!deptRatings[emp.department]) {
        deptRatings[emp.department] = { total: 0, count: 0 };
      }
      deptRatings[emp.department].total += emp.rate;
      deptRatings[emp.department].count += 1;
    });

    const averages: { [key: string]: number } = {};
    for (const dept in deptRatings) {
      averages[dept] = deptRatings[dept].total / deptRatings[dept].count;
    }

    return averages;
  }
  deptRatings: { [key: string]: { total: number; count: number } } = {};
  openEmployeeRatingsReport() {
    this.getemployeeRatings();
    this.employeeRatings.forEach((emp: any) => {
      if (!this.deptRatings[emp.department]) {
        this.deptRatings[emp.department] = { total: 0, count: 0 };
      }
      this.deptRatings[emp.department].total += emp.rate;
      this.deptRatings[emp.department].count += 1;
    });

    const averages: { [key: string]: number } = {};
    for (const dept in this.deptRatings) {
      averages[dept] =
        this.deptRatings[dept].total / this.deptRatings[dept].count;
    }

    return averages;
  }
  roundValue(value: number): number {
    return Math.round(value);
  }

  //vacation report
  openEmployeeVacationsModal() {
    this.HrService.getStaff().subscribe({
      next: (res: any) => {
        this.employeesList = res.result.data;
        const modal = new bootstrap.Modal(
          document.getElementById('employeeVacationsModal')
        );
        modal.show();
      },
      error: (err: any) => {
        console.error('Error loading employees list', err);
      },
    });
  }

  loadEmployeeVacations() {
    if (!this.selectedEmployeeName) return;

    this.reportService
      .getEmployeeVacationsReport(this.selectedEmployeeName)
      .subscribe({
        next: (data) => {
          console.log('📋 Employee Vacations:', data);
          this.employeeVacations = data;
        },
        error: (err) => {
          console.error('Error loading employee vacations', err);
        },
      });
  }

  vacationTypeMap: { [key: string]: string } = {
    SickLeave: 'مرضية',
    EmergencyLeave: 'طارئة',
    MarriageLeave: 'زواج',
    BereavementLeave: 'وفاة',
    MaternityLeave: 'وضع',
    AnnualLeave: 'سنوية',
    TravelLeave: 'سفر',
    StudyLeave: 'دراسية',
    PaternityLeave: 'أبوة',
  };

  //punishments report
  openEmployeePunishmentsModal() {
    this.HrService.getStaff().subscribe({
      next: (res: any) => {
        this.employeesList = res.result.data;
        const modal = new bootstrap.Modal(
          document.getElementById('employeePunishmentsModal')
        );
        modal.show();
      },
      error: (err) => {
        console.error('Error loading employees list', err);
      },
    });
  }

  loadEmployeePunishments() {
    if (!this.selectedEmployeeName) return;

    this.reportService
      .getEmployeePunishmentsReport(this.selectedEmployeeName)
      .subscribe({
        next: (data) => {
          console.log('📋 Employee Punishments:', data);
          this.employeePunishments = data;
        },
        error: (err) => {
          console.error('Error loading employee punishments', err);
        },
      });
  }
  getpunishmentType(punishmentType: string): string {
    const map: { [key: string]: string } = {
      Warning: 'لفت نظر',
      Deduction: 'خصم',
    };
    return map[punishmentType] || punishmentType;
  }

  //Employee Turnover Report
  openEmployeeTurnoverReport() {
    this.reportService.getEmployeeTurnoverReport().subscribe({
      next: (data) => {
        console.log('📊 Employee Turnover Report:', data);
        this.employeeTurnoverReport = data;

        this.calculateDepartmentTurnover();

        const modal = new bootstrap.Modal(
          document.getElementById('employeeTurnoverModal')
        );
        modal.show();
      },
      error: (err) => {
        console.error('Error loading turnover report', err);
      },
    });
  }

  calculateDepartmentTurnover() {
    const deptGroups: any = {};

    this.employeeTurnoverReport.employees.forEach((emp: any) => {
      const dept = emp.department || 'غير محدد';
      if (!deptGroups[dept]) deptGroups[dept] = { total: 0, resigned: 0 };
      deptGroups[dept].total++;
      if (emp.status === 'OnLeave' || emp.status === 'Suspended')
        deptGroups[dept].resigned++;
    });

    this.employeeTurnoverReport.departmentRates = Object.keys(deptGroups).map(
      (dept) => {
        const d = deptGroups[dept];
        const rate = (d.resigned / d.total) * 100;
        return { department: dept, rate: Math.round(rate * 10) / 10 };
      }
    );
  }

  resetFilters() {
    this.selectedMonth = null;
    this.selectedYear = null;
    this.attendanceReport = [];
    this.employees = [];
  }

  openReport(report: any) {
    console.log('Opening report:', report.key);
    this.loadReportData(report.key);
  }

  loadReportData(reportKey: string) {
    switch (reportKey) {
      // الموارد البشرية
      case 'attendance':
      case 'salaries':
      case 'insurance':
      case 'vacations':
      case 'evaluation':
      case 'disciplinary':
      case 'turnover':
        this.loadHRData();
        break;

      //slararies report
      case 'monthlySalaries':
        this.loadMonthlySalaries();
        break;
      // tax and insurance report
      case 'TaxandInsurance':
        this.openInsuranceTaxReport();
        break;

      //Rating report
      case 'employeeRatings':
        this.openEmployeeRatingsReport();
        break;

      // employee turnover report
      case 'employeeTurnover':
        this.openEmployeeTurnoverReport();
        break;

      // vacations report
      case 'employeeVacations':
        this.openEmployeeVacationsModal();
        break;

      // punishments report
      case 'punishments':
        this.openEmployeePunishmentsModal();
        break;

      // attendance report
      case 'attendance':
        this.openAttendanceReportModal();
        break;

      default:
        console.warn('No data loader defined for', reportKey);
    }
  }
  loadHRData() {}

  downloadPdf() {
    this.pdfService.downloadActiveReport();
  }
}
