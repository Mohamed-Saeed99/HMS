import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { forkJoin } from 'rxjs';
import { PdfService } from '../../../../Services/HMS/pdf.service';
import { ReportService } from '../../../../Services/HMS/report.service';
import { SettingService } from '../../../../Services/HMS/setting.service';
import { FinancialService } from '../../../../Services/HMS/financial.service';
declare var bootstrap: any;
@Component({
  selector: 'app-finance-reports',
  templateUrl: './finance-reports.component.html',
  styleUrl: './finance-reports.component.css',
})
export class FinanceReportsComponent {
  //
  generalLedgerFilterForm!: FormGroup;
  assistantLedgerFilterForm!: FormGroup;
  generalLedgerData!: any;
  assistantLedgerData!: any;
  isGeneralLedger = true;
  accountName!: string;
  totalGeneralBalance = 0;
  //
  filterAgingForm!: FormGroup;
  agingReport!: any;
  //
  filterInvoiceForm!: FormGroup;
  filteredInvoices!: any[];
  //
  filterTaxForm!: FormGroup;
  taxReport!: any;
  taxSummary!: any;
  //
  filterEntriesForm!: FormGroup;
  filteredEntries!: any[];
  //
  trialBalanceForm!: FormGroup;
  trialBalanceData!: any;
  //
  balanceSheetForm!: FormGroup;
  balanceSheetData!: any;
  //
  financialAnalysisForm!: FormGroup;
  financialAnalysisData!: any;
  //
  incomeStatementForm!: FormGroup;
  incomeStatementData!: any;
  // Data For Forms
  accounts!: any[];
  accountForGeneralLedger!: any[];
  accountForAssistantLedger!: any[];
  entries!: any[];
  costCenters!: any[];
  customers!: any[];
  suppliers!: any[];
  invoices!: any[];
  allRevenueTypes!: any;
  constructor(
    private fb: FormBuilder,
    private pdfService: PdfService,
    private reportService: ReportService,
    private messageService: MessageService,
    private financeService: FinancialService,
    private sysService: SettingService
  ) {
    this.generalLedgerFilterForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      accountId: [null, Validators.required],
    });

    this.assistantLedgerFilterForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      accountId: [null, Validators.required],
    });

    this.filterAgingForm = this.fb.group({
      fromDate: ['', Validators.required],
      toDate: ['', Validators.required],
      customerId: [null],
    });

    this.filterInvoiceForm = this.fb.group({
      fromDate: ['', Validators.required],
      toDate: ['', Validators.required],
      customerId: [''],
      revenueTypeId: [''],
      paymentStatus: [''],
    });

    this.filterTaxForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      customerId: [''],
      revenueTypeId: [''],
    });

    this.filterEntriesForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      restrictionType: [''],
      accountingGuidance: [''],
      costCenterId: [''],
      accountId: [''],
    });

    this.trialBalanceForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });

    this.balanceSheetForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });

    this.financialAnalysisForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });

    this.incomeStatementForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
  }

  applyGeneralLedgerFilter() {
    const { fromDate, toDate, accountId } = this.generalLedgerFilterForm.value;
    this.reportService.getGeneralLedger(fromDate, toDate, accountId).subscribe({
      next: (res: any) => {
        this.isGeneralLedger = true;
        this.accountName = this.accounts.find(
          (account: any) => account.id === accountId
        )?.nameAR;
        this.generalLedgerData = res.result;
        this.totalGeneralBalance = this.generalLedgerData
          .filter((x: any, i: any) => i !== 0)
          .reduce((sum: any, x: any) => sum + (x.balance || 0), 0);
        const modal = new bootstrap.Modal(
          document.getElementById('BigLedgerReportModal')!
        );
        modal.show();
        console.log('filterated Entries For Ledger', this.generalLedgerData);
      },
      error: (err: any) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading data',
        });
      },
    });
  }

  applyAssistantLedgerFilter() {
    const { fromDate, toDate, accountId } =
      this.assistantLedgerFilterForm.value;
    this.reportService.getGeneralLedger(fromDate, toDate, accountId).subscribe({
      next: (res: any) => {
        this.accountName = this.accounts.find(
          (account: any) => account.id === accountId
        )?.nameAR;
        this.generalLedgerData = res.result;
        this.isGeneralLedger = false;
        const modal = new bootstrap.Modal(
          document.getElementById('ledgerReportModal')!
        );
        modal.show();
        console.log('filterated Entries For Ledger', this.generalLedgerData);
      },
      error: (err: any) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading data',
        });
      },
    });
  }

  calculateAgingReport() {
    const fromDate = this.filterAgingForm.get('fromDate')?.value;
    const toDate = this.filterAgingForm.get('toDate')?.value;
    const customerId = this.filterAgingForm.get('customerId')?.value || '';
    this.reportService.getAgingReport(fromDate, toDate, customerId).subscribe({
      next: (res: any) => {
        this.agingReport = res.result.customers;
        console.log('Aging Report : ', this.agingReport);
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading aging report',
        });
      },
    });
  }

  filterDueInvoices() {
    if (!this.invoices || !Array.isArray(this.invoices)) {
      console.warn('لا توجد فواتير متاحة للفلترة بعد.');
      this.filteredInvoices = [];
      return;
    }

    const { fromDate, toDate, customerId, revenueTypeId, paymentStatus } =
      this.filterInvoiceForm.value;

    this.filteredInvoices = this.invoices.filter((inv) => {
      const date = new Date(inv.invoiceDate);
      const isDeleted = inv.isDeleted;
      const matchDate =
        (!fromDate || date >= new Date(fromDate)) &&
        (!toDate || date <= new Date(toDate));

      const matchCustomer = !customerId || inv.customerId === +customerId;

      const matchRevenue =
        !revenueTypeId || inv.revenueTypeId === +revenueTypeId;

      const unpaid = inv.remainingAmount > 0;
      const partial = inv.paidAmount > 0 && inv.remainingAmount > 0;

      const matchStatus =
        !paymentStatus ||
        (paymentStatus === 'PartiallyPaid' && partial) ||
        (paymentStatus === 'Pending' && unpaid);

      return (
        matchDate && matchCustomer && matchRevenue && matchStatus && !isDeleted
      );
    });
    console.log('Filtered Invoices : ', this.filteredInvoices);
  }

  calculateTaxReport() {
    const { fromDate, toDate, customerId } = this.filterTaxForm.value;
    const from = new Date(fromDate);
    const to = new Date(toDate);
    const filteredInvoices = this.invoices.filter((inv: any) => {
      const isDeleted = inv.isDeleted;
      const invDate = new Date(inv.invoiceDate);
      const hasTax = inv.taxAmount > 0;
      const hasWithholding = inv.items?.some(
        (i: any) => i.itemWithholdingTaxAmount > 0
      );
      return (
        invDate >= from &&
        invDate <= to &&
        (!customerId || inv.customerId === customerId) &&
        (hasTax || hasWithholding) &&
        !isDeleted
      );
    });

    const globalTaxTotals: Record<string, number> = {};
    this.taxReport = filteredInvoices.map((inv) => {
      const taxGroups: any = {};

      if (inv.taxName && inv.taxAmount) {
        taxGroups[inv.taxName] = (taxGroups[inv.taxName] || 0) + inv.taxAmount;
      }

      if (inv.items && inv.items.length > 0) {
        inv.items.forEach((item: any) => {
          if (item.withholdingTaxName && item.itemWithholdingTaxAmount > 0) {
            taxGroups[item.withholdingTaxName] =
              (taxGroups[item.withholdingTaxName] || 0) +
              item.itemWithholdingTaxAmount;
          }
        });
      }

      const taxDetails = Object.entries(taxGroups).map(
        ([name, amount]: any) => {
          const isWithholding = name.includes('خصم');
          const sign = isWithholding ? '-' : '+';
          globalTaxTotals[name] = (globalTaxTotals[name] || 0) + amount;

          return {
            name,
            amount,
            sign,
            isWithholding,
          };
        }
      );

      const totalWithholding = taxDetails
        .filter((t) => t.isWithholding)
        .reduce((sum, t) => sum + t.amount, 0);

      const totalAddedTax = taxDetails
        .filter((t) => !t.isWithholding)
        .reduce((sum, t) => sum + t.amount, 0);

      const totalAfterAllTaxes =
        inv.subtotal + totalAddedTax - totalWithholding;

      return {
        ...inv,
        taxDetails,
        totalAddedTax,
        totalWithholding,
        totalAfterAllTaxes,
      };
    });

    const totalNet = this.taxReport.reduce(
      (sum: number, inv: any) => sum + (inv.subtotal || 0),
      0
    );
    const totalTaxAdded = this.taxReport.reduce(
      (sum: number, inv: any) => sum + (inv.totalAddedTax || 0),
      0
    );
    const totalWithholding = this.taxReport.reduce(
      (sum: number, inv: any) => sum + (inv.totalWithholding || 0),
      0
    );
    const netAfterWithholding = totalNet + totalTaxAdded - totalWithholding;

    this.taxSummary = {
      totalNet,
      totalTaxAdded,
      totalWithholding,
      netAfterWithholding,
      globalTaxTotals: Object.entries(globalTaxTotals).map(
        ([name, amount]) => ({
          name,
          amount: Number(amount),
        })
      ),
    };
  }

  applyEntriesFilter() {
    const {
      fromDate,
      toDate,
      restrictionNumber,
      description,
      restrictionType,
      accountingGuidance,
      costCenterId,
      accountId,
    } = this.filterEntriesForm.value;

    this.filteredEntries = this.entries.filter((e) => {
      const date = new Date(e.restrictionDate);
      const from = new Date(fromDate);
      const to = new Date(toDate);

      const matchesDate = date >= from && date <= to;
      const matchesNumber = restrictionNumber
        ? e.restrictionNumber
            ?.toLowerCase()
            .includes(restrictionNumber.toLowerCase())
        : true;
      const matchesDesc = description
        ? e.description?.toLowerCase().includes(description.toLowerCase())
        : true;
      const matchesRestrictionType = restrictionType
        ? e.restrictionType === restrictionType
        : true;
      const matchesAccountingGuidance = accountingGuidance
        ? e.accountingGuidance === accountingGuidance
        : true;
      const matchesCostCenter = costCenterId
        ? e.details?.some(
            (d: any) =>
              d.costCenterName
                ?.toLowerCase()
                .includes(costCenterId.toLowerCase()) ||
              d.costCenterId?.toString() === costCenterId
          )
        : true;
      const matchesAccountId = accountId
        ? e.details?.some(
            (d: any) =>
              d.accountName?.toLowerCase().includes(accountId.toLowerCase()) ||
              d.accountId?.toString() === accountId
          )
        : true;

      return (
        matchesDate &&
        matchesNumber &&
        matchesDesc &&
        matchesRestrictionType &&
        matchesAccountingGuidance &&
        matchesCostCenter &&
        matchesAccountId
      );
    });

    console.log('Filtered Entries:', this.filteredEntries);
  }

  applyTrialBalanceFilter() {
    const { fromDate, toDate, reportType } = this.trialBalanceForm.value;
    if (new Date(fromDate) > new Date(toDate)) {
      this.messageService.add({
        severity: 'error',
        summary: 'حدث خطأ',
        detail: 'تاريخ البداية يجب أن يكون قبل تاريخ النهاية',
      });
      return;
    }
    this.reportService.getTrialBalance(fromDate, toDate).subscribe({
      next: (res: any) => {
        this.trialBalanceData = res.result;
        console.log('Trial Balance Data', this.trialBalanceData);
      },
      error: (err: any) => {
        this.messageService.add({
          severity: 'error',
          summary: 'حدث خطأ',
          detail: 'خطأ في تحميل البيانات',
        });
      },
    });
  }

  applyBalanceSheetFilter() {
    const fromDate = this.balanceSheetForm.value.fromDate;
    const toDate = this.balanceSheetForm.value.toDate;
    this.reportService.getBalanceSheetReport(fromDate, toDate).subscribe({
      next: (data) => {
        this.balanceSheetData = data.result;
        console.log('Balance Sheet Report:', this.balanceSheetData);
      },
      error: (err) => {
        console.error('Error loading balance sheet report', err);
      },
    });
  }

  applyFinancialAnalysisFilter() {
    const fromDate = this.financialAnalysisForm.value.fromDate;
    const toDate = this.financialAnalysisForm.value.toDate;
    this.reportService.getFinancialAnalysisReport(fromDate, toDate).subscribe({
      next: (data) => {
        this.financialAnalysisData = data.result;
        console.log('Financial Analysis Report:', this.financialAnalysisData);
      },
      error: (err) => {
        console.error('Error loading financial analysis report', err);
      },
    });
  }

  applyIncomeStatementFilter() {
    const fromDate = this.incomeStatementForm.value.fromDate;
    const toDate = this.incomeStatementForm.value.toDate;
    this.reportService.getIncomeStatementReport(fromDate, toDate).subscribe({
      next: (data) => {
        this.incomeStatementData = data.result;
        console.log('Income Statement Report:', this.incomeStatementData);
      },
      error: (err) => {
        console.error('Error loading income statement report', err);
      },
    });
  }
  //

  openReport(report: any) {
    console.log('Opening report:', report.key);
    this.loadReportData(report.key);
  }

  loadReportData(reportKey: string) {
    switch (reportKey) {
      case 'generalLedger':
      case 'assistantLedger':
        this.loadAccounts();
        break;

      case 'dailyEntries':
        this.loadDailyEntriesRelatedData();
        this.loadAccounts();
        break;
      case 'aging':
      case 'dueInvoices':
        this.loadCustomersAndSuppliers();
        break;

      case 'tax':
        this.loadCustomersAndSuppliers();
        this.loadAccounts();
        break;

      case 'auditBalance':
      case 'balanceSheet':
      case 'incomeStatement':
        this.loadAccountsAndEntries();
        break;
      default:
        console.warn('No data loader defined for', reportKey);
    }
  }

  loadAccounts() {
    this.financeService.getAllAccounts().subscribe({
      next: (res: any) => {
        this.accounts = res.result;
        this.accountForGeneralLedger = this.accounts.filter(
          (a: any) => a.isParent
        );
        this.accountForAssistantLedger = this.accounts.filter(
          (a: any) => !a.isParent
        );
        console.log('Accounts loaded');
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading accounts',
        });
      },
    });
  }

  loadDailyEntriesRelatedData() {
    forkJoin({
      entries: this.financeService.getDailyRestrictions(1, 10000, ''),
      costCenters: this.financeService.getAllCostCenters(),
      accounts: this.financeService.getAllAccounts(),
    }).subscribe({
      next: (res: any) => {
        this.entries = res.entries.result.data;
        this.costCenters = res.costCenters.result;
        this.accounts = res.accounts.result;
        console.log('Daily entries data loaded');
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading daily entries data',
        });
      },
    });
  }

  loadCustomersAndSuppliers() {
    forkJoin({
      suppliers: this.financeService.getAllProviders(1, 10000, ''),
      revenueTypes: this.financeService.getAllAccounts(),
    }).subscribe({
      next: (res: any) => {
        this.customers = res.customers.result.data;
        this.suppliers = res.suppliers.result.data;
        this.allRevenueTypes = res.revenueTypes.result.filter(
          (a: any) => a.parentAccountName == 'الإيرادات'
        );
        console.log('Rev Types', this.allRevenueTypes);

        console.log('Customers & Suppliers loaded');
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading customers/suppliers',
        });
      },
    });
  }

  loadAccountsAndEntries() {
    forkJoin({
      accounts: this.financeService.getAllAccounts(),
      entries: this.financeService.getDailyRestrictions(1, 10000, ''),
    }).subscribe({
      next: (res: any) => {
        this.accounts = res.accounts.result;
        this.entries = res.entries.result.data;
        console.log('Accounts & Entries loaded');
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Error loading balance sheet data',
        });
      },
    });
  }

  get totals() {
    if (!this.agingReport || this.agingReport.length === 0) {
      return { r0: 0, r1: 0, r2: 0, r3: 0, total: 0 };
    }

    return {
      r0: this.agingReport.reduce(
        (acc: any, row: any) => acc + (row.range0To30 || 0),
        0
      ),
      r1: this.agingReport.reduce(
        (acc: any, row: any) => acc + (row.range31To60 || 0),
        0
      ),
      r2: this.agingReport.reduce(
        (acc: any, row: any) => acc + (row.range61To90 || 0),
        0
      ),
      r3: this.agingReport.reduce(
        (acc: any, row: any) => acc + (row.rangeOver90 || 0),
        0
      ),
      total: this.agingReport.reduce(
        (acc: any, row: any) => acc + (row.total || 0),
        0
      ),
    };
  }
  getTotalOpeningDebit(): number {
    return this.trialBalanceData.reduce(
      (sum: number, item: any) => sum + (item.openingDebit || 0),
      0
    );
  }

  getTotalOpeningCredit(): number {
    return this.trialBalanceData.reduce(
      (sum: number, item: any) => sum + (item.openingCredit || 0),
      0
    );
  }
  getTotalDebit(): number {
    return this.calculateTotal(this.trialBalanceData, 'totalDebit');
  }

  getTotalCredit(): number {
    return this.calculateTotal(this.trialBalanceData, 'totalCredit');
  }

  getTotalBalanceDebit(): number {
    return this.calculateTotal(this.trialBalanceData, 'balanceDebit');
  }

  getTotalBalanceCredit(): number {
    return this.calculateTotal(this.trialBalanceData, 'balanceCredit');
  }

  private calculateTotal(
    accounts: any[],
    field: 'totalDebit' | 'totalCredit' | 'balanceDebit' | 'balanceCredit'
  ): number {
    return accounts.reduce((sum, account) => sum + account[field], 0);
  }

  getPaymentStatus(invoice: any) {
    if (invoice.status === 'Pending') {
      return 'غير مدفوع';
    } else if (invoice.status === 'PartiallyPaid') {
      return 'مدفوع جزئيا';
    } else if (invoice.status === 'Paid') {
      return 'مدفوع';
    } else {
      return 'غير صحيح';
    }
  }

  getCounterpartyAccount(entry: any): string {
    if (entry.from === this.accountName) return entry.to || '-';
    if (entry.to === this.accountName) return entry.from || '-';
    if (entry.from === null) return entry.to || '-';
    if (entry.to === null) return entry.from || '-';
    if (entry.debits > 0 && entry.to) return entry.to;
    if (entry.credits > 0 && entry.from) return entry.from;

    return '-';
  }

  downloadPdf() {
    this.pdfService.downloadActiveReport();
  }
  // resetFilters() {
  //   this.generalLedgerFilterForm.reset();
  //   this.assistantLedgerFilterForm.reset();
  //   this.filterAgingForm.reset();
  //   this.filterInvoiceForm.reset();
  //   this.filterTaxForm.reset();
  //   this.filterEntriesForm.reset();
  //   this.trialBalanceForm.reset();
  //   this.balanceSheetForm.reset();
  // }
  resetGeneralLedgerFilter() {
    this.generalLedgerFilterForm.reset();
  }
  resetAssistantLedgerFilter() {
    this.assistantLedgerFilterForm.reset();
  }
  resetAgingFilter() {
    this.filterAgingForm.reset();
  }
  resetInvoiceFilter() {
    this.filterInvoiceForm.reset();
  }
  resetTaxFilter() {
    this.filterTaxForm.reset();
  }
  resetEntriesFilter() {
    this.filterEntriesForm.reset();
  }
  resetTrialBalanceFilter() {
    this.trialBalanceForm.reset();
  }
  resetBalanceSheetFilter() {
    this.balanceSheetForm.reset();
  }
  resetFinancialAnalysisFilter() {
    this.financialAnalysisForm.reset();
  }
  resetIncomeStatementFilter() {
    this.incomeStatementForm.reset();
  }
}
