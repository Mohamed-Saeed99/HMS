import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ReportService } from '../../../../Services/HMS/report.service';
import { PdfService } from '../../../../Services/HMS/pdf.service';
import { AdmissionService } from '../../../../Services/HMS/admission.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
declare var bootstrap: any;
import { Chart } from 'angular-highcharts';

@Component({
  selector: 'app-medical-reports',
  templateUrl: './medical-reports.component.html',
  styleUrl: './medical-reports.component.css',
})
export class MedicalReportsComponent {
  sectionTitle = 'تقارير المستشفى وخدماتها';
  sectionIcon = 'fa-chart-line';

  reports = [
    {
      key: 'medicalServices',
      modal: '#medicalServicesFilterModal',
      icon: 'fa-stethoscope',
      title: 'الخدمات الطبية المقدمة',
    },
    {
      key: 'servicesByDepartment',
      modal: '#departmentServicesFilterModal',
      icon: 'fa-hospital',
      title: 'الخدمات حسب القسم',
    },
    {
      key: 'patientsStats',
      modal: '#newReturningPatientsFilterModal',
      icon: 'fa-users',
      title: 'المرضى الجدد والمترددين',
    },
    // {
    //   key: 'doctorsFinancial',
    //   modal: '#doctorsFinancialModal',
    //   icon: 'fa-user-doctor',
    //   title: 'الأطباء ومستحقاتهم',
    // },
    {
      key: 'trend',
      modal: '#trendsFilterModal',
      icon: 'fa-gauge-high',
      title: 'تقرير المؤشرات',
    },
    {
      key: 'performanceReport',
      modal: '#performanceFilterModal',
      icon: 'fa-gauge-high',
      title: 'تقرير الأداء',
    },
    // {
    //   key: 'executiveReport',
    //   modal: '#executiveFilterModal',
    //   icon: 'fa-brain',
    //   title: 'لوحة مؤشرات المستشفى',
    // },
  ];
  // Forms
  medicalServiceFilterForm!: FormGroup;
  departmentServicesFilterForm!: FormGroup;
  newReturningPatientsFilterForm!: FormGroup;
  trendsFilterForm!: FormGroup;
  performanceFilterForm!: FormGroup;
  executiveForm!: FormGroup;
  // Data
  medicalServicesReport!: any;
  departmentServicesReport!: any;
  newReturningPatientsReport!: any;
  trendsReport!: any;
  performanceReport!: any;
  executiveReport!: any;
  executiveOverviewCards!: any;
  intelligenceData!: any;
  // Data for select
  departments!: any;
  doctors!: any;
  // Charts
  revenueTrendChart!: Chart;
  activityTrendChart!: Chart;
  patientsChart!: Chart;
  constructor(
    private fb: FormBuilder,
    private reportService: ReportService,
    private admisionService: AdmissionService,
    private doctorService: StaffService,
    private pdfService: PdfService,
  ) {
    this.medicalServiceFilterForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      departmentId: [''],
      serviceType: [''],
    });
    this.departmentServicesFilterForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      seviceScope: [''],
    });
    this.newReturningPatientsFilterForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      encounterType: [''],
      doctorId: [''],
    });
    this.trendsFilterForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      period: ['Daily', Validators.required],
      departmentId: [''],
      doctorId: [''],
    });
    this.performanceFilterForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      target: ['Department', Validators.required],
      departmentId: [''],
      doctorId: [''],
    });
    this.executiveForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
  }
  ngOnInit() {
    this.getDeps();
    this.getDoctors();
  }
  getDeps() {
    this.admisionService.getDepartments().subscribe({
      next: (res) => {
        this.departments = res.result.data;
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  getDoctors() {
    this.doctorService.getDoctors('', 1, 1000).subscribe({
      next: (res: any) => {
        this.doctors = res.result.data;
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  openReport(report: any) {
    console.log('Opening report:', report.key);
  }

  applyMedicalServiceFilter() {
    if (this.medicalServiceFilterForm.invalid) {
      this.medicalServiceFilterForm.markAllAsTouched();
      return;
    }

    const { fromDate, toDate, departmentId, serviceType } =
      this.medicalServiceFilterForm.value;

    this.reportService
      .getMedicalServicesReport(fromDate, toDate, departmentId, serviceType)
      .subscribe((res) => {
        this.medicalServicesReport = res.result;
      });

    const modal = new bootstrap.Modal(
      document.getElementById('medicalServicesReportModal')!,
    );
    modal.show();
  }

  applyDepartmentServicesFilter() {
    if (this.departmentServicesFilterForm.invalid) {
      this.departmentServicesFilterForm.markAllAsTouched();
      return;
    }

    const { fromDate, toDate, seviceScope } =
      this.departmentServicesFilterForm.value;

    this.reportService
      .getServicesByDepartmentReport(fromDate, toDate, seviceScope)
      .subscribe((res) => {
        this.departmentServicesReport = res.result;
      });

    const modal = new bootstrap.Modal(
      document.getElementById('departmentServicesReportModal')!,
    );
    modal.show();
  }

  applyNewReturningPatientsFilter() {
    if (this.newReturningPatientsFilterForm.invalid) {
      this.newReturningPatientsFilterForm.markAllAsTouched();
      return;
    }

    const { fromDate, toDate, encounterType, doctorId } =
      this.newReturningPatientsFilterForm.value;

    this.reportService
      .getNewReturningPatientsReport(fromDate, toDate, encounterType, doctorId)
      .subscribe((res) => {
        this.newReturningPatientsReport = res.result;
        this.preparePatientsChart();
      });

    const modal = new bootstrap.Modal(
      document.getElementById('newReturningPatientsReportModal')!,
    );
    modal.show();
  }

  preparePatientsChart() {
    const categories = ['مرضى جدد', 'مرضى مترددين'];

    const data = [
      this.newReturningPatientsReport.newPatients,
      this.newReturningPatientsReport.returningPatients,
    ];

    this.buildPatientsChart(categories, data);
  }

  buildPatientsChart(categories: string[], data: number[]) {
    this.patientsChart = new Chart({
      chart: {
        type: 'pie',
        height: 350,
      },
      title: {
        text: 'توزيع المرضى (جدد / مترددين)',
      },
      subtitle: {
        text: `إجمالي المرضى: ${this.newReturningPatientsReport.totalPatients}`,
      },

      tooltip: {
        pointFormat: '<b>{point.y}</b> مريض ({point.percentage:.1f}%)',
      },
      plotOptions: {
        pie: {
          allowPointSelect: true,
          cursor: 'pointer',
          dataLabels: {
            enabled: true,
            format: '{point.name}: {point.percentage:.1f}%',
          },
        },
      },
      series: [
        {
          name: 'المرضى',
          type: 'pie',
          data: [
            {
              name: categories[0],
              y: data[0],
              color: '#198754', // success
            },
            {
              name: categories[1],
              y: data[1],
              color: '#fd7e14', // warning
            },
          ],
        },
      ],
      credits: { enabled: false },
    });
  }

  applyTrendsFilter() {
    if (this.trendsFilterForm.invalid) {
      this.trendsFilterForm.markAllAsTouched();
      return;
    }

    const { fromDate, toDate, period, departmentId, doctorId } =
      this.trendsFilterForm.value;

    this.reportService
      .getTrendsReport(fromDate, toDate, period, departmentId, doctorId)
      .subscribe((res) => {
        this.trendsReport = res.result;
        this.prepareTrendCharts();
      });

    const modal = new bootstrap.Modal(
      document.getElementById('trendsReportModal')!,
    );
    modal.show();
  }
  prepareTrendCharts() {
    const categories = this.trendsReport.data.map((x) =>
      new Date(x.periodDate).toLocaleDateString('ar-EG'),
    );

    const revenues = this.trendsReport.data.map((x) => x.totalRevenue);
    const services = this.trendsReport.data.map((x) => x.servicesCount);
    const patients = this.trendsReport.data.map((x) => x.patientsCount);

    this.buildRevenueChart(categories, revenues);
    this.buildActivityChart(categories, services, patients);
  }
  buildRevenueChart(categories: string[], revenues: number[]) {
    this.revenueTrendChart = new Chart({
      chart: {
        type: 'line',
        height: 350,
      },
      title: {
        text: 'اتجاه الإيرادات',
      },
      xAxis: {
        categories,
        title: { text: 'الفترة' },
      },
      yAxis: {
        title: { text: 'الإيراد (ج.م)' },
      },
      tooltip: {
        valueSuffix: ' ج.م',
      },
      series: [
        {
          name: 'الإيراد',
          type: 'line',
          data: revenues,
          color: '#0d6efd',
        },
      ],
      credits: { enabled: false },
    });
  }

  buildActivityChart(
    categories: string[],
    services: number[],
    patients: number[],
  ) {
    this.activityTrendChart = new Chart({
      chart: {
        height: 350,
      },
      title: {
        text: 'حركة الخدمات والمرضى',
      },
      xAxis: {
        categories,
      },
      yAxis: [
        {
          title: { text: 'عدد الخدمات' },
        },
        {
          title: { text: 'عدد المرضى' },
          opposite: true,
        },
      ],
      tooltip: {
        shared: true,
      },
      series: [
        {
          name: 'الخدمات',
          type: 'column',
          data: services,
          color: '#198754',
        },
        {
          name: 'المرضى',
          type: 'line',
          yAxis: 1,
          data: patients,
          color: '#fd7e14',
        },
      ],
      credits: { enabled: false },
    });
  }

  applyPerformanceFilter() {
    if (this.performanceFilterForm.invalid) {
      this.performanceFilterForm.markAllAsTouched();
      return;
    }

    const { fromDate, toDate, target, departmentId, doctorId } =
      this.performanceFilterForm.value;

    this.reportService
      .getPerformanceReport(fromDate, toDate, target, departmentId, doctorId)
      .subscribe((res) => {
        this.performanceReport = res.result;
      });

    const modal = new bootstrap.Modal(
      document.getElementById('performanceReportModal')!,
    );
    modal.show();
  }
  applyExecutiveReportFilter() {
    if (this.executiveForm.invalid) {
      this.executiveForm.markAllAsTouched();
      return;
    }

    const { fromDate, toDate } = this.executiveForm.value;

    this.reportService.getExecutiveReport(fromDate, toDate).subscribe((res) => {
      this.executiveReport = res.result;

      const o = this.executiveReport.overview;

      this.executiveOverviewCards = [
        {
          title: 'إجمالي الإيرادات',
          value: o.totalRevenue,
          icon: 'fa-money-bill-wave',
          color: 'text-success',
        },
        {
          title: 'إجمالي المصروفات',
          value: o.totalExpenses,
          icon: 'fa-file-invoice-dollar',
          color: 'text-danger',
        },
        {
          title: 'صافي الربح',
          value: o.netProfit,
          icon: 'fa-chart-line',
          color: 'text-primary',
        },
        {
          title: 'عدد المرضى',
          value: o.totalPatients,
          icon: 'fa-users',
          color: 'text-info',
        },
        {
          title: 'عدد الخدمات',
          value: o.totalServices,
          icon: 'fa-stethoscope',
          color: 'text-warning',
        },
      ];

      const modal = new bootstrap.Modal(
        document.getElementById('executiveReportModal')!,
      );
      modal.show();
    });
  }
  openHospitalIntelligence() {
    this.reportService.getHospitalIntelligence().subscribe((res) => {
      this.intelligenceData = res.result;

      const modal = new bootstrap.Modal(
        document.getElementById('hospitalIntelligenceModal')!,
      );
      modal.show();
    });
  }

  //
  getTotalCount() {
    return this.medicalServicesReport.reduce((sum, x) => sum + x.totalCount, 0);
  }

  getTotalRevenue() {
    return this.medicalServicesReport.reduce(
      (sum, x) => sum + x.totalRevenue,
      0,
    );
  }

  getTotalServicesCount(): number {
    if (!this.departmentServicesReport?.length) return 0;

    return this.departmentServicesReport.reduce(
      (sum, x) => sum + (x.totalServicesCount || 0),
      0,
    );
  }

  getTotalRevenueForDepartments(): number {
    if (!this.departmentServicesReport?.length) return 0;

    return this.departmentServicesReport.reduce(
      (sum, x) => sum + (x.totalRevenue || 0),
      0,
    );
  }

  getTotalExpenses(): number {
    if (!this.departmentServicesReport?.length) return 0;

    return this.departmentServicesReport.reduce(
      (sum, x) => sum + (x.totalExpenses || 0),
      0,
    );
  }

  getTotalNetRevenue(): number {
    if (!this.departmentServicesReport?.length) return 0;

    return this.departmentServicesReport.reduce(
      (sum, x) => sum + (x.netRevenue || 0),
      0,
    );
  }
  getPerformanceLevelArabic(level: string): string {
    switch (level) {
      case 'High':
        return 'مرتفع';
      case 'Medium':
        return 'متوسط';
      case 'Low':
        return 'منخفض';
      default:
        return level;
    }
  }
  getInsightClass(level: string): string {
    switch (level) {
      case 'Positive':
        return 'alert-success';
      case 'Warning':
        return 'alert-warning';
      case 'Negative':
        return 'alert-danger';
      default:
        return 'alert-info';
    }
  }

  downloadPdf() {
    this.pdfService.downloadActiveReport();
  }

  resetForm(form: FormGroup) {
    form.reset();
  }
}
