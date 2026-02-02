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
  selector: 'app-purchases-reports',
  templateUrl: './purchases-reports.component.html',
  styleUrl: './purchases-reports.component.css',
})
export class PurchasesReportsComponent {
  // Data for Forms
  purchaseOrders: any[] = [];
  reciptPermissions: any[] = [];
  stores: any[] = [];
  suppliers: any[] = [];
  items: any[] = [];
  //
  filteredPermissions: any[] = [];
  filteredOrders: any[] = [];
  activeSuppliersData: any;
  filteredReceipts: any[] = [];
  supplierPerformanceData!: any;
  // Forms
  purchaseFilterForm!: FormGroup;
  openPurchaseOrdersFilterForm!: FormGroup;
  activeSuppliersForm!: FormGroup;
  unpaidReceiptsFilterForm!: FormGroup;
  supplierPerformanceForm!: FormGroup;
  // Helpers
  expandedIndex: number | null = null;
  //
  pagingFilterModelSelect: any = {
    pageSize: 10000,
    currentPage: 1,
    filterList: [],
  };
  constructor(
    private reportService: ReportService,
    private financialService: FinancialService,
    private sysService: SettingService,
    private messageService: MessageService,
    private fb: FormBuilder,
    private pdfService: PdfService
  ) {
    this.purchaseFilterForm = this.fb.group({
      fromDate: ['', Validators.required],
      toDate: ['', Validators.required],
      supplierId: [''],
      storeId: [''],
    });
    this.openPurchaseOrdersFilterForm = this.fb.group({
      fromDate: ['', Validators.required],
      toDate: ['', Validators.required],
      supplierId: [''],
    });
    this.activeSuppliersForm = this.fb.group({
      fromDate: ['', Validators.required],
      toDate: ['', Validators.required],
    });
    this.unpaidReceiptsFilterForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      supplierId: [''],
    });
    this.supplierPerformanceForm = this.fb.group({
      fromDate: ['', Validators.required],
      toDate: ['', Validators.required],
      supplierId: [''],
    });
  }

  applyPurchaseFilter() {
    const { fromDate, toDate, supplierId, storeId } =
      this.purchaseFilterForm.value;

    this.filteredPermissions = this.reciptPermissions.filter((p) => {
      const date = new Date(p.permissionDate);
      const from = fromDate ? new Date(fromDate) : null;
      const to = toDate ? new Date(toDate) : null;

      const dateInRange = (!from || date >= from) && (!to || date <= to);

      const supplierMatch = !supplierId || p.targetId == supplierId;
      const storeMatch = !storeId || p.storeId == storeId;

      const hasPurchaseOrder = !!p.purchaseOrderNumber;

      return dateInRange && supplierMatch && storeMatch && hasPurchaseOrder;
    });

    console.log('Filtered Permissions:', this.filteredPermissions);

    const modal = new bootstrap.Modal(
      document.getElementById('purchaseReportModal')!
    );
    modal.show();
  }

  applyOpenPurchaseOrdersFilter() {
    const { fromDate, toDate, supplierId } =
      this.openPurchaseOrdersFilterForm.value;

    this.filteredOrders = this.purchaseOrders.filter((o) => {
      const isOpen = !o.hasReceiptPermission;

      const orderDate = new Date(o.orderDate);
      const from = fromDate ? new Date(fromDate) : null;
      const to = toDate ? new Date(toDate) : null;
      const dateInRange =
        (!from || orderDate >= from) && (!to || orderDate <= to);

      const supplierMatch = !supplierId || o.supplierId == supplierId;

      return isOpen && dateInRange && supplierMatch;
    });

    console.log('Filtered Open Orders:', this.filteredOrders);

    const modal = new bootstrap.Modal(
      document.getElementById('openPurchaseOrdersModal')!
    );
    modal.show();
  }

  applyActiveSuppliersFilter() {
    const { fromDate, toDate } = this.activeSuppliersForm.value;
    this.reportService.getActiveSuppliers({ fromDate, toDate }).subscribe({
      next: (data) => {
        this.activeSuppliersData = data.result;
        console.log('Active Suppliers Report:', this.activeSuppliersData);
      },
      error: (err) => {
        console.error('Error loading active suppliers report', err);
      },
    });
  }

  applyUnpaidReceiptsFilter() {
    const { fromDate, toDate, supplierId } =
      this.unpaidReceiptsFilterForm.value;

    this.filteredReceipts = this.reciptPermissions.filter((r: any) => {
      const isUnpaid = !r.isPaid;
      const receiptDate = new Date(r.permissionDate);
      const from = fromDate ? new Date(fromDate) : null;
      const to = toDate ? new Date(toDate) : null;
      const isDeleted = !r.isDeleted;
      const type = r.type == 'Supplier';
      const dateInRange =
        (!from || receiptDate >= from) && (!to || receiptDate <= to);
      const supplierMatch = !supplierId || r.targetId == supplierId;

      return isUnpaid && dateInRange && supplierMatch && isDeleted && type;
    });

    console.log('Filtered Unpaid Receipts:', this.filteredReceipts);

    const modal = new bootstrap.Modal(
      document.getElementById('unpaidReceiptsModal')!
    );
    modal.show();
  }

  applySupplierPerformanceFilter() {
    const { fromDate, toDate } = this.supplierPerformanceForm.value;
    this.reportService
      .getSupplierPerformanceReport({ fromDate, toDate })
      .subscribe({
        next: (data) => {
          this.supplierPerformanceData = data.result;
          console.log(
            'Supplier Performance Report:',
            this.supplierPerformanceData
          );
        },
        error: (err) => {
          console.error('Error loading supplier performance report', err);
        },
      });
  }

  openReport(report: any) {
    console.log('Opening report:', report.key);
    this.loadReportData(report.key);
  }

  loadReportData(reportKey: string) {
    switch (reportKey) {
      // المشتريات
      case 'purchaseFilterModal':
      case 'openPurchaseOrdersFilterModal':
      case 'activeSuppliers':
      case 'unpaidInvoicesModal':
      case 'supplierPerformance':
        this.loadPurchasesData();
        break;
      default:
        console.warn('No data loader defined for', reportKey);
    }
  }

  loadPurchasesData() {
    forkJoin({
      purchaseOrders: this.financialService.getPurchaseOrders(
        this.pagingFilterModelSelect
      ),
      reciptPermissions: this.financialService.getReceiptPermissions(
        this.pagingFilterModelSelect
      ),
      stores: this.financialService.getStores(this.pagingFilterModelSelect),
      providers: this.financialService.getAllProviders(1, 1000, ''),
      items: this.financialService.getItems(this.pagingFilterModelSelect),
    }).subscribe({
      next: (res: any) => {
        this.purchaseOrders = res.purchaseOrders.result.data;
        this.reciptPermissions = res.reciptPermissions.result.data;
        this.stores = res.stores.result;
        this.suppliers = res.providers.result.data;
        this.items = res.items.result.data;
        console.log('Purchase Orders : ', this.purchaseOrders);
        console.log('Recipt Permissions : ', this.reciptPermissions);
        console.log('Stores : ', this.stores);
        console.log('Suppliers : ', this.suppliers);
        console.log('Items : ', this.items);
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

  toggleDetails(index: number) {
    this.expandedIndex = this.expandedIndex === index ? null : index;
  }

  getTotalPriceForItems(p: any): number {
    if (!p.items?.length) return 0;
    return p.items.reduce(
      (sum: number, item: any) => sum + Number(item.totalPrice || 0),
      0
    );
  }

  getfilteredPermissionsGrandTotal(): number {
    if (!this.filteredPermissions?.length) return 0;
    return this.filteredPermissions.reduce(
      (sum, p) => sum + this.getTotalPriceForItems(p),
      0
    );
  }

  getOrderTotal(order: any): number {
    return order.items?.reduce(
      (sum: number, item: any) =>
        sum + (item.unitPrice || 0) * (item.requestedQuantity || 0),
      0
    );
  }

  getfilteredOrdersGrandTotal(): number {
    return this.filteredOrders?.reduce(
      (sum: number, order: any) => sum + this.getOrderTotal(order),
      0
    );
  }

  getReceiptTotal(receipt: any): number {
    return receipt.remainingAmount || 0;
  }

  getFilteredReceiptsGrandTotal(): number {
    return (
      this.filteredReceipts?.reduce(
        (sum, r) => sum + (r.remainingAmount || 0),
        0
      ) || 0
    );
  }

  downloadPdf() {
    this.pdfService.downloadActiveReport();
  }

  // resetFilters() {
  //   this.purchaseFilterForm.reset();
  //   this.openPurchaseOrdersFilterForm.reset();
  //   this.activeSuppliersForm.reset();
  //   this.unpaidReceiptsFilterForm.reset();
  //   this.supplierPerformanceForm.reset();
  // }
  resetPurchaseFilter() {
    this.purchaseFilterForm.reset();
  }
  resetOpenPurchaseOrdersFilter() {
    this.openPurchaseOrdersFilterForm.reset();
  }
  resetActiveSuppliersFilter() {
    this.activeSuppliersForm.reset();
  }
  resetUnpaidReceiptsFilter() {
    this.unpaidReceiptsFilterForm.reset();
  }
  resetSupplierPerformanceFilter() {
    this.supplierPerformanceForm.reset();
  }
}
