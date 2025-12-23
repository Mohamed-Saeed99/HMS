import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import Highcharts from 'highcharts';
import { MessageService } from 'primeng/api';
import { ReportService } from '../../../../Services/HMS/report.service';
import { PdfService } from '../../../../Services/HMS/pdf.service';
declare var bootstrap: any;
@Component({
  selector: 'app-general-reports',
  templateUrl: './general-reports.component.html',
  styleUrl: './general-reports.component.css',
})
export class GeneralReportsComponent {
  campanyPerformanceForm!: FormGroup;
  campanyPerformanceData!: any;
  //
  profitsLossesFilterForm!: FormGroup;
  profitsLossesData!: any;
  //
  filterKPIForm!: FormGroup;
  kpiData!: any;
  //
  cashFlowForm!: FormGroup;
  cashFlowData!: any;

  months = [
    { name: 'يناير', value: 1 },
    { name: 'فبراير', value: 2 },
    { name: 'مارس', value: 3 },
    { name: 'أبريل', value: 4 },
    { name: 'مايو', value: 5 },
    { name: 'يونيو', value: 6 },
    { name: 'يوليو', value: 7 },
    { name: 'أغسطس', value: 8 },
    { name: 'سبتمبر', value: 9 },
    { name: 'أكتوبر', value: 10 },
    { name: 'نوفمبر', value: 11 },
    { name: 'ديسمبر', value: 12 },
  ];
  constructor(
    private reportService: ReportService,
    private messageService: MessageService,
    private pdfService: PdfService,
    private fb: FormBuilder
  ) {
    this.campanyPerformanceForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
    this.profitsLossesFilterForm = this.fb.group({
      year: [new Date().getFullYear(), Validators.required],
      month: [new Date().getMonth() + 1, Validators.required],
    });
    this.filterKPIForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
    this.cashFlowForm = this.fb.group({
      fromDate: [null, Validators.required],
    });
  }
  downloadPdf() {
    this.pdfService.downloadActiveReport();
  }
  openReport(report: any) {
    console.log('Opening report:', report.key);
    this.loadReportData(report.key);
  }

  loadReportData(reportKey: string) {
    switch (reportKey) {
      case 'companyPerformance':
      case 'revenuesExpenses':
      case 'budgetComparison':
      case 'kpi':
      case 'cashFlow':
      case 'profitLoss':
        this.loadFinancialOverviewData();
        break;
    }
  }
  loadFinancialOverviewData() {}
  resetFilters() {
    this.campanyPerformanceForm.reset();
    this.profitsLossesFilterForm.reset();
    this.filterKPIForm.reset();
  }
  // Company Performance
  applyCompanyPerformanceFilter() {
    const { fromDate, toDate } = this.campanyPerformanceForm.value;

    this.reportService.getCompanyPerformance(fromDate, toDate).subscribe({
      next: (res: any) => {
        this.campanyPerformanceData = res.result;
        console.log('Company Performance Data', this.campanyPerformanceData);

        const modal = new bootstrap.Modal(
          document.getElementById('campanyPerformanceReportModal')!
        );
        modal.show();
        setTimeout(() => {
          this.renderRevenueExpensesChart(
            this.campanyPerformanceData.revenueExpensesAnalysis
          );
          this.renderFinancialSummaryChart(
            this.campanyPerformanceData.financialSummary
          );
          this.renderFinancialRatiosChart(
            this.campanyPerformanceData.financialRatios,
            this.campanyPerformanceData.operationalIndicators
          );
        }, 300);
      },
      error: (err: any) => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تحميل تقرير الأداء العام',
        });
      },
    });
  }
  // Revenues and Expenses
  applyProfitsLossesFilter() {
    const { year, month } = this.profitsLossesFilterForm.value;

    this.reportService.getProfitLossReport(year, month).subscribe({
      next: (res: any) => {
        this.profitsLossesData = res.result;

        setTimeout(() => {
          this.renderIncomeExpensesChart(this.profitsLossesData);
          this.renderIncomeExpensesPie(this.profitsLossesData);
        }, 300);
      },
      error: (err: any) => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تحميل تقرير الإيرادات والمصروفات',
        });
      },
    });
  }
  // KPI
  getKPIReport() {
    this.reportService.getKPIReport(this.filterKPIForm.value).subscribe({
      next: (res: any) => {
        this.kpiData = res.result;
        console.log(this.kpiData);
        setTimeout(() => this.renderKpiCharts(this.kpiData), 300);
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading data',
        });
      },
    });
  }
  // Cash Flow
  applyCashFlowFilter() {
    const { fromDate } = this.cashFlowForm.value;
    this.reportService.getCashFlowReport(fromDate).subscribe({
      next: (res: any) => {
        // حفظ البيانات الأساسية من API
        const apiData = res.result.result;
        this.cashFlowData = apiData;
        console.log('Cash Flow Data', this.cashFlowData);

        // إعداد Chart
        this.renderCashFlowChart(this.cashFlowData);
      },
      error: (err: any) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading cash flow data',
        });
      },
    });
  }
  //
  renderRevenueExpensesChart(data: any[]) {
    const months = data.map((x) => x.month);
    const revenues = data.map((x) => x.revenue);
    const expenses = data.map((x) => x.expenses);
    const profit = data.map((x) => x.profit);
    const textColor = this.getCssVariable('--text-color-2');
    Highcharts.chart('revenueExpensesChart', {
      chart: {
        type: 'line',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'الإيرادات والمصروفات والأرباح الشهرية',
        style: { color: textColor },
      },
      xAxis: {
        categories: months,
        style: { color: textColor },
        labels: { style: { color: textColor } },
      },
      yAxis: {
        title: { text: 'القيمة (جنيه)', style: { color: textColor } },
        labels: { style: { color: textColor } },
      },
      tooltip: {
        shared: true,
        valueSuffix: ' جنيه',
        style: { color: textColor },
      },
      series: [
        { type: 'line', name: 'الإيرادات', data: revenues, color: '#28a745' },
        { type: 'line', name: 'المصروفات', data: expenses, color: '#dc3545' },
        { type: 'line', name: 'صافي الربح', data: profit, color: '#007bff' },
      ],
      credits: { enabled: false },
    } as Highcharts.Options);
  }

  renderFinancialSummaryChart(summary: any) {
    const textColor = this.getCssVariable('--text-color-2');
    Highcharts.chart('financialSummaryChart', {
      chart: {
        type: 'pie',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'توزيع الإيرادات والمصروفات وصافي الربح',
        style: { color: textColor },
      },
      tooltip: {
        pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>',
        style: { color: textColor },
      },
      plotOptions: {
        pie: {
          allowPointSelect: true,
          cursor: 'pointer',
          dataLabels: {
            enabled: true,
            format: '<b>{point.name}</b>: {point.y:.1f} جنيه',
          },
        },
      },
      series: [
        {
          type: 'pie',
          name: 'النسبة',
          data: [
            { name: 'الإيرادات', y: summary.totalRevenue, color: '#28a745' },
            { name: 'المصروفات', y: summary.totalExpenses, color: '#dc3545' },
            { name: 'صافي الربح', y: summary.netProfit, color: '#007bff' },
          ],
        },
      ],
      credits: { enabled: false },
    } as Highcharts.Options);
  }
  renderFinancialRatiosChart(ratios: any, indicators: any) {
    const textColor = this.getCssVariable('--text-color-2');
    Highcharts.chart('financialRatiosChart', {
      chart: {
        type: 'column',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: { text: 'المؤشرات والنسب المالية', style: { color: textColor } },
      xAxis: {
        categories: [
          'هامش إجمالي',
          'ROI',
          'كفاءة التدفق النقدي',
          'معدل التحصيل',
          'نسبة المصروفات/الإيرادات',
        ],
        style: { color: textColor },
        labels: { style: { color: textColor } },
      },
      yAxis: {
        title: { text: 'النسبة (%)', style: { color: textColor } },
        labels: { style: { color: textColor } },
      },
      tooltip: { valueSuffix: ' %', style: { color: textColor } },
      series: [
        {
          type: 'column',
          name: 'القيمة (%)',
          data: [
            ratios.grossMargin,
            ratios.roi,
            ratios.cashFlowEfficiency,
            indicators.collectionRate,
            indicators.expenseToRevenueRatio,
          ],
          color: '#17a2b8',
        },
      ],
      credits: { enabled: false },
    } as Highcharts.Options);
  }

  renderIncomeExpensesChart(data: any) {
    const textColor = this.getCssVariable('--text-color-2');
    Highcharts.chart('incomeExpensesChart', {
      chart: {
        type: 'column',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'الإيرادات مقابل المصروفات',
        style: { color: 'rgb(167 167 167)' },
      },
      xAxis: {
        categories: ['الإيرادات', 'المصروفات', 'صافي الربح'],
        style: { color: 'rgb(167 167 167)' },
        labels: {
          style: { color: 'rgb(167 167 167)' },
        },
      },
      yAxis: {
        title: { text: 'القيمة (جنيه)', style: { color: 'rgb(167 167 167)' } },
        labels: {
          style: { color: 'rgb(167 167 167)' },
        },
      },
      tooltip: { valueSuffix: ' جنيه', style: { color: textColor } },
      series: [
        {
          type: 'column',
          name: 'القيمة',
          data: [data.totalRevenues, data.totalExpenses, data.netProfit],
          colorByPoint: true,
          colors: ['#28a745', '#dc3545', '#007bff'],
        },
      ],
      legend: {
        itemStyle: {
          color: 'rgb(167 167 167)',
          fontSize: '13px',
        },
      },
      credits: { enabled: false },
    } as Highcharts.Options);
  }

  renderIncomeExpensesPie(data: any) {
    const textColor = this.getCssVariable('--text-color-2');
    Highcharts.chart('incomeExpensesPie', {
      chart: {
        type: 'pie',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'نسب توزيع الإيرادات والمصروفات وصافي الربح',
        style: { color: 'rgb(167 167 167)' },
      },
      tooltip: {
        pointFormat: '<b>{point.y:.1f} جنيه</b>',
        style: { color: textColor },
      },
      plotOptions: {
        pie: {
          allowPointSelect: true,
          cursor: 'pointer',
          dataLabels: {
            enabled: true,
            format: '<b>{point.name}</b>: {point.percentage:.1f} %',
          },
        },
      },
      series: [
        {
          type: 'pie',
          name: 'النسبة',
          data: [
            { name: 'إيرادات', y: data.totalRevenues, color: '#28a745' },
            { name: 'مصروفات', y: data.totalExpenses, color: '#dc3545' },
            { name: 'صافي الربح', y: data.netProfit, color: '#007bff' },
          ],
        },
      ],
      credits: { enabled: false },
    } as Highcharts.Options);
  }

  renderKpiCharts(kpi: any) {
    this.renderRevenueExpensesKPIChart(kpi);

    this.renderFinancialRatiosPieChart(kpi);

    this.renderRoiCollectionChart(kpi);
  }
  renderRevenueExpensesKPIChart(kpi: any) {
    const revenue = kpi?.financial?.totalRevenue || 0;
    const expenses = kpi?.financial?.operatingExpenses || 0;
    const profit = kpi?.financial?.actualNetProfit || 0;
    const textColor = this.getCssVariable('--text-color-2');
    Highcharts.chart('revenueExpensesKPIChart', {
      chart: {
        type: 'column',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'الإيرادات والمصروفات وصافي الربح',
        style: { color: textColor },
        labels: {
          style: { color: textColor },
        },
      },
      xAxis: {
        categories: ['الإيرادات', 'المصروفات', 'صافي الربح'],
        style: { color: textColor },
        labels: {
          style: { color: textColor },
        },
      },
      yAxis: {
        title: { text: 'القيمة (جنيه)', style: { color: textColor } },
        labels: { style: { color: textColor } },
      },
      tooltip: { valueSuffix: ' جنيه', style: { color: textColor } },
      series: [
        {
          type: 'column',
          name: 'القيمة',
          data: [revenue, expenses, profit],
          colorByPoint: true,
          colors: ['#28a745', '#dc3545', '#007bff'],
        },
      ],
      credits: { enabled: false },
    } as Highcharts.Options);
  }
  renderFinancialRatiosPieChart(kpi: any) {
    const netProfitMargin = kpi?.financial?.netProfitMargin || 0;
    const roi = kpi?.financial?.roi || 0;
    const collectionRate = kpi?.financial?.collectionRate || 0;
    const textColor = this.getCssVariable('--text-color-2');
    Highcharts.chart('financialRatiosPieChart', {
      chart: {
        type: 'pie',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: { text: 'توزيع النسب المالية', style: { color: textColor } },
      tooltip: {
        pointFormat: '<b>{point.y:.1f}%</b>',
        style: { color: textColor },
      },
      series: [
        {
          type: 'pie',
          innerSize: '60%',
          data: [
            { name: 'هامش الربح الصافي', y: netProfitMargin, color: '#28a745' },
            { name: 'العائد على الاستثمار', y: roi, color: '#007bff' },
            { name: 'معدل التحصيل', y: collectionRate, color: '#ffc107' },
          ],
        },
      ],
      credits: { enabled: false },
    } as Highcharts.Options);
  }

  renderRoiCollectionChart(kpi: any) {
    const roi = kpi?.financial?.roi || 0;
    const collectionRate = kpi?.financial?.collectionRate || 0;
    const textColor = this.getCssVariable('--text-color-2');
    Highcharts.chart('roiCollectionChart', {
      chart: {
        type: 'bar',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'العائد على الاستثمار مقابل معدل التحصيل',
        style: { color: textColor },
      },
      xAxis: {
        categories: ['ROI', 'معدل التحصيل'],
        labels: {
          style: { color: textColor },
        },
      },
      yAxis: {
        title: {
          text: 'النسبة %',
          style: { color: textColor },
        },
        labels: {
          style: { color: textColor },
        },
        gridLineColor: 'rgba(255,255,255,0.1)',
      },
      tooltip: { valueSuffix: ' %', style: { color: textColor } },
      series: [
        {
          type: 'bar',
          name: 'النسبة',
          data: [roi, collectionRate],
          colorByPoint: true,
          colors: ['#007bff', '#ffc107'],
        },
      ],
      credits: { enabled: false },
    } as Highcharts.Options);
  }

  renderCashFlowChart(data: any) {
    const textColor = this.getCssVariable('--text-color-2');
    const categories = [
      'صافي الربح',
      'المدفوعات المستحقة للموردين',
      'المخزون',
      'صافي التدفق النقدي',
    ];
    const values = [
      data.netProfit,
      data.accountsReceivable,
      data.inventory,
      data.netCashFromOperations,
    ];

    Highcharts.chart('cashFlowChart', {
      chart: {
        type: 'column',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: { text: 'تقرير التدفقات النقدية', style: { color: textColor } },
      xAxis: { categories: categories, style: { color: textColor } },
      yAxis: { title: { text: 'القيمة (جنيه)', style: { color: textColor } } },
      tooltip: {
        shared: true,
        valueSuffix: ' جنيه',
        style: { color: textColor },
      },
      series: [
        {
          type: 'column',
          name: 'القيمة',
          data: values,
          colorByPoint: true,
          colors: ['#28a745', '#007bff', '#ffc107', '#6f42c1'], // ألوان لكل بند
        },
      ],
      credits: { enabled: false },
    } as Highcharts.Options);
  }

  getCssVariable(variable: string) {
    return getComputedStyle(document.documentElement).getPropertyValue(
      variable
    );
  }
}
