import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { forkJoin } from 'rxjs';
import { PdfService } from '../../../../Services/HMS/pdf.service';
import { ReportService } from '../../../../Services/HMS/report.service';
import { FinancialService } from '../../../../Services/HMS/financial.service';
declare var bootstrap: any;

@Component({
  selector: 'app-inventory-reports',
  templateUrl: './inventory-reports.component.html',
  styleUrl: './inventory-reports.component.css',
})
export class InventoryReportsComponent {
  // Data for forms
  inactiveItems: any[] = [];
  stores: any[] = [];
  items: any[] = [];
  mainGroups: any[] = [];
  itemGroups: any[] = [];
  selectedStoreName!: string;
  itemLimitData!: any;
  reportSummary!: any;
  // Reports Data
  storeMovementData!: any;
  groupedItemGroups!: any;
  storeName!: string;
  itemMovementData!: any;
  storeIssuedData!: any;
  storeRateData!: any;
  // Froms
  storeMovementForm!: FormGroup;
  itemMovementForm!: FormGroup;
  selectedStoreId: number | null = null;
  storeIssuedForm!: FormGroup;
  storeRateForm!: FormGroup;
  pagingFilterModelSelect: any = {
    pageSize: 10000,
    currentPage: 1,
    filterList: [],
  };
  constructor(
    private reportService: ReportService,
    private messageService: MessageService,
    private financialService: FinancialService,
    private pdfService: PdfService,
    private fb: FormBuilder
  ) {
    this.storeMovementForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      storeId: [null, Validators.required],
      mainGroupId: [''],
      itemGroupId: [''],
    });
    this.itemMovementForm = this.fb.group({
      itemId: [null, Validators.required],
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      storeId: [null, Validators.required],
    });
    this.storeIssuedForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
      storeId: [null, Validators.required],
      type: [''],
    });
    this.storeRateForm = this.fb.group({
      storeId: [null, Validators.required],
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
  }
  getStoreMovement() {
    let { storeId, fromDate, toDate, mainGroupId, itemGroupId } =
      this.storeMovementForm.value;

    mainGroupId = mainGroupId || '';
    itemGroupId = itemGroupId || '';

    this.reportService
      .getStoreMovement(storeId, fromDate, toDate, mainGroupId, itemGroupId)
      .subscribe({
        next: (res: any) => {
          this.storeMovementData = res.result || [];
          this.processStoreMovementData(res.result);
          this.storeName = this.stores.find((s) => s.id === storeId)?.name;
          console.log('Store Movement', this.storeMovementData);
        },
        error: () => {
          this.messageService.add({
            severity: 'error',
            summary: 'خطأ',
            detail: 'حدث خطأ أثناء تحميل تقرير حركة المستودع',
          });
        },
      });
  }

  processStoreMovementData(rawData: any[]) {
    const mainGroupsMap = new Map<number, any>();

    rawData.forEach((mg) => {
      let mainGroup = mainGroupsMap.get(mg.mainGroupId);

      if (!mainGroup) {
        mainGroup = {
          mainGroupId: mg.mainGroupId,
          mainGroupName: mg.mainGroupName,
          lastReceiptPermissionNumber: mg.lastReceiptPermissionNumber,
          materialIssuePermissionNumber: mg.materialIssuePermissionNumber,
          itemGroupsMap: new Map<number, any>(),
        };
        mainGroupsMap.set(mg.mainGroupId, mainGroup);
      }

      mg.itemGroups.forEach((ig: any) => {
        let itemGroup = mainGroup.itemGroupsMap.get(ig.itemGroupId);

        if (!itemGroup) {
          itemGroup = {
            itemGroupId: ig.itemGroupId,
            itemGroupName: ig.itemGroupName,
            items: [],
          };
          mainGroup.itemGroupsMap.set(ig.itemGroupId, itemGroup);
        }

        itemGroup.items.push(...ig.items);
      });
    });

    this.storeMovementData = Array.from(mainGroupsMap.values()).map((mg) => ({
      mainGroupId: mg.mainGroupId,
      mainGroupName: mg.mainGroupName,
      lastReceiptPermissionNumber: mg.lastReceiptPermissionNumber,
      materialIssuePermissionNumber: mg.materialIssuePermissionNumber,
      itemGroups: Array.from(mg.itemGroupsMap.values()),
    }));
  }

  getItemMovement() {
    const { itemId, fromDate, toDate, storeId } = this.itemMovementForm.value;

    this.reportService
      .getItemMovement(itemId, fromDate, toDate, storeId)
      .subscribe({
        next: (res: any) => {
          this.itemMovementData = res.result || [];
          console.log('Item Movement', this.itemMovementData);
        },
        error: () => {
          this.messageService.add({
            severity: 'error',
            summary: 'خطأ',
            detail: 'حدث خطأ أثناء تحميل تقرير حركة الأصناف',
          });
        },
      });
  }

  loadItemOrderLimit() {
    if (!this.selectedStoreId) return;

    const selectedStore = this.stores.find(
      (s) => s.id === this.selectedStoreId
    );
    this.selectedStoreName = selectedStore?.name || '';

    this.reportService
      .getItemsOrderLimit(this.selectedStoreId)
      .subscribe((res) => {
        this.itemLimitData = this.mergeMainGroups(res.result);

        let totalItems = 0,
          belowLimitCount = 0,
          affectedGroups = 0;

        this.itemLimitData.forEach((main: any) => {
          main.itemGroups.forEach((group: any) => {
            affectedGroups++;
            group.items.forEach((item: any) => {
              totalItems++;
              if (item.balance < item.orderLimit) belowLimitCount++;
            });
          });
        });

        this.reportSummary = { totalItems, belowLimitCount, affectedGroups };
        new bootstrap.Modal(document.getElementById('itemOrderLimit')!).show();
        const filterModal = bootstrap.Modal.getInstance(
          document.getElementById('itemOrderLimitFilter')!
        );
        filterModal?.hide();
      });
  }

  mergeMainGroups(data: any[]): any[] {
    const mergedMap = new Map<number, any>();

    data.forEach((mainGroup) => {
      const mainGroupId = mainGroup.mainGroupId;

      if (mergedMap.has(mainGroupId)) {
        const existingMainGroup = mergedMap.get(mainGroupId);

        mainGroup.itemGroups.forEach((newGroup: any) => {
          const existingGroupIndex = existingMainGroup.itemGroups.findIndex(
            (g: any) => g.itemGroupId === newGroup.itemGroupId
          );

          if (existingGroupIndex === -1) {
            existingMainGroup.itemGroups.push(newGroup);
          } else {
            const existingGroup =
              existingMainGroup.itemGroups[existingGroupIndex];
            newGroup.items.forEach((newItem: any) => {
              const existingItemIndex = existingGroup.items.findIndex(
                (i: any) => i.itemId === newItem.itemId
              );

              if (existingItemIndex === -1) {
                existingGroup.items.push(newItem);
              }
            });
          }
        });
      } else {
        mergedMap.set(mainGroupId, { ...mainGroup });
      }
    });

    return Array.from(mergedMap.values());
  }

  getStoreIssuedReport() {
    const { storeId, type, fromDate, toDate } = this.storeIssuedForm.value;

    this.reportService.getIssue(storeId, type, fromDate, toDate).subscribe({
      next: (res: any) => {
        this.storeIssuedData = res.result;
        console.log('Store Issued Report:', this.storeIssuedData);
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تحميل تقرير المنصرف من المخزن',
        });
      },
    });
  }

  getStoreRate() {
    const { storeId, fromDate, toDate } = this.storeRateForm.value;

    this.reportService.getStoreRate(storeId, fromDate, toDate).subscribe({
      next: (res: any) => {
        this.storeRateData = this.mergeStoreRateGroups(res.result || []);
        console.log('Store Rate', this.storeRateData);
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تحميل تقرير حركة المستودع',
        });
      },
    });
  }

  mergeStoreRateGroups(data: any[]): any[] {
    const mergedMap = new Map<number, any>();

    data.forEach((mainGroup) => {
      const mainGroupId = mainGroup.mainGroupId;

      if (mergedMap.has(mainGroupId)) {
        const existingMainGroup = mergedMap.get(mainGroupId);

        mainGroup.itemGroups.forEach((newGroup: any) => {
          const existingGroupIndex = existingMainGroup.itemGroups.findIndex(
            (g: any) => g.itemGroupId === newGroup.itemGroupId
          );

          if (existingGroupIndex === -1) {
            existingMainGroup.itemGroups.push(newGroup);
          } else {
            const existingGroup =
              existingMainGroup.itemGroups[existingGroupIndex];
            newGroup.items.forEach((newItem: any) => {
              const existingItemIndex = existingGroup.items.findIndex(
                (i: any) => i.itemId === newItem.itemId
              );

              if (existingItemIndex === -1) {
                existingGroup.items.push(newItem);
              } else {
                const existingItem = existingGroup.items[existingItemIndex];
                existingItem.balance += newItem.balance;
                existingItem.totalAmount += newItem.totalAmount;
              }
            });
          }
        });
      } else {
        mergedMap.set(mainGroupId, { ...mainGroup });
      }
    });

    return Array.from(mergedMap.values());
  }

  getStoreRateSummary() {
    let totalItems = 0;
    let totalBalance = 0;
    let totalAmount = 0;
    let totalGroups = 0;

    this.storeRateData.forEach((main: any) => {
      main.itemGroups.forEach((group: any) => {
        totalGroups++;
        group.items.forEach((item: any) => {
          totalItems++;
          totalBalance += item.balance;
          totalAmount += item.totalAmount;
        });
      });
    });

    return {
      totalItems,
      totalBalance,
      totalAmount,
      totalGroups,
      averageAmount: totalItems > 0 ? totalAmount / totalItems : 0,
    };
  }

  openReport(report: any) {
    this.loadReportData(report.key);
  }

  loadReportData(reportKey: string) {
    switch (reportKey) {
      case 'stockBalance':
      case 'itemMovement':
      case 'itemOrderLimitFilter':
      case 'stockCount':
      case 'damaged':
      case 'storeRate':
        this.loadInventoryData();
        break;

      case 'stagnentItems':
        this.getInactiveItems();
        break;
      default:
        console.warn('No data loader defined for', reportKey);
    }
  }
  loadInventoryData() {
    forkJoin({
      stores: this.financialService.getStores(this.pagingFilterModelSelect),
      items: this.financialService.getItems(this.pagingFilterModelSelect),
      mainGroups: this.financialService.getMainGroups(
        this.pagingFilterModelSelect
      ),
      itemGroups: this.financialService.getItemsGroups(
        this.pagingFilterModelSelect
      ),
    }).subscribe({
      next: (res: any) => {
        this.stores = res.stores.result;
        this.items = res.items.result.data;
        this.mainGroups = res.mainGroups.result;
        this.itemGroups = res.itemGroups.result;
        console.log('Stores : ', this.stores);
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
  getInactiveItems() {
    this.reportService.getInactiveItems().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.inactiveItems = res.result;
          const modal = new bootstrap.Modal(
            document.getElementById('stagnentItemsModal')!
          );
          modal.show();
        }
      },
      error: () => {
        this.inactiveItems = [];
      },
    });
  }

  getTotalCurrentBalance(): number {
    return (
      this.inactiveItems?.reduce(
        (sum, item) => sum + (item.currentBalance || 0),
        0
      ) || 0
    );
  }

  getType(type: string) {
    switch (type) {
      case 'Sales':
        return 'مبيعات';
      case 'Manufacturing':
        return 'تصنيع';
      case 'Return':
        return 'مرتجع';
      case 'Transfer':
        return 'تحويل لمخزن اخر';
      case 'Return':
        return 'مرتجع';
      case 'Waste':
        return 'هالك';
      case 'Supplier':
        return 'استلام من مورد';
      case 'StoreTransfer':
        return 'استلام من مخزن اخر';
      case 'InventoryIncrease':
        return 'زيادة جرد';
      case 'SalesReturn':
        return 'مرتجع مبيعات';
      default:
        return type;
    }
  }

  downloadPdf() {
    this.pdfService.downloadActiveReport();
  }
  resetStoreMovementForm() {
    this.storeMovementForm.reset();
  }
  resetItemMovementForm() {
    this.itemMovementForm.reset();
  }
  resetStoreIssuedForm() {
    this.storeIssuedForm.reset();
  }
  resetStoreRateForm() {
    this.storeRateForm.reset();
  }
}
