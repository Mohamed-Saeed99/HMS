import {
  ChangeDetectorRef,
  Component,
  ElementRef,
  OnInit,
  ViewChild,
} from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormArray } from '@angular/forms';
import Swal from 'sweetalert2';
import html2pdf from 'html2pdf.js';
import { MessageService } from 'primeng/api';
import {
  PagingFilterModel,
  FilterModel,
} from '../../../../Models/Generics/PagingFilterModel';
import { FinancialService } from '../../../../Services/HMS/financial.service';
import { todayDateValidator } from '../../../../validators/today-date.validator';
export declare var bootstrap: any;

@Component({
  selector: 'app-add-items',
  templateUrl: './add-items.component.html',
  styleUrl: './add-items.component.css',
})
export class AddItemsComponent implements OnInit {
  @ViewChild('printSection') printSection!: ElementRef;
  @ViewChild('printEntrySection') printEntrySection!: ElementRef;
  data: any = {};
  username =
    sessionStorage.getItem('firstName') +
    '' +
    sessionStorage.getItem('lastName');
  get today(): string {
    const date = new Date();
    const dateStr = date.toLocaleDateString('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });

    const timeStr = date.toLocaleTimeString('ar-EG', {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true,
    });

    return `${dateStr} - الساعة ${timeStr}`;
  }

  //
  filterForm!: FormGroup;
  addPermissionForm!: FormGroup;
  TitleList = ['المخازن', 'إذن إستلام'];
  //
  adds: any[] = [];
  total = 0;
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 50,
    filterList: [],
  };
  pagingFilterModelSelect: PagingFilterModel = {
    currentPage: 1,
    pageSize: 100,
    filterList: [],
  };
  //
  allItems: any[] = [];
  allUnits: any[] = [];
  suppliers: any[] = [];
  stores: any[] = [];
  purchaseRequests: any[] = [];
  purchaseOrders: any[] = [];
  //
  isFilter: boolean = true;
  //
  userRole: string | null = null;
  selectedPermission: any;

  constructor(
    private fb: FormBuilder,
    private financialService: FinancialService,
    private cdr: ChangeDetectorRef,
    private toastrService: MessageService
  ) {
    this.filterForm = this.fb.group({
      SearchText: [],
      type: [''],
      responsible: [''],
    });
    this.addPermissionForm = this.fb.group({
      documentNumber: ['', Validators.required],
      permissionDate: [
        new Date().toISOString().substring(0, 10),
        [todayDateValidator],
      ],
      notes: [''],
      items: this.fb.array([this.createItemGroup()]),
      storeId: [''],
      targetId: [''],
      purchaseOrderId: [''],
    });
  }
  ngOnInit(): void {
    this.getReceiptPermissions();
    this.getItems();
    this.getUnits();
    this.getSuppliers();
    this.getStores();
    this.getPurchaseRequests();
    this.getPurchaseOrders();
    this.setupQuotationSelectionListener();
    this.addPermissionForm.valueChanges.subscribe((formValues) => {
      console.log('Current form values:', formValues);
    });
    this.userRole = sessionStorage.getItem('role');
  }
  createItemGroup(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      unit: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
      unitPrice: [1, [Validators.required, Validators.min(1)]],
      totalPrice: [''],
      batchNumber: [''],
      productionDate: [''],
      expiryDate: [''],
    });
  }
  get items(): FormArray {
    return this.addPermissionForm.get('items') as FormArray;
  }

  addItemRow() {
    this.items.push(this.createItemGroup());
  }

  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }

  // setupQuotationSelectionListener() {
  //   this.addPermissionForm
  //     .get('purchaseOrderId')
  //     ?.valueChanges.subscribe((id: number) => {
  //       if (id) {
  //         this.financialService
  //           .getPurchaseOrdersById(id)
  //           .subscribe((res: any) => {
  //             const order = res.result;
  //             console.log('order', order);

  //             this.addPermissionForm.patchValue({
  //               supplierId: order.supplierId,
  //               notes: order.description || '',
  //             });
  //             this.items.clear();
  //             order.items.forEach((item: any) => {
  //               this.items.push(
  //                 this.fb.group({
  //                   id: [item.id, Validators.required],
  //                   unit: [item.unit || ''],
  //                   quantity: [
  //                     item.requestedQuantity || 1,
  //                     Validators.required,
  //                   ],
  //                   unitPrice: [item.unitPrice || 0, Validators.required],
  //                   totalPrice: [item.totalPrice || 0],
  //                   notes: [''],
  //                 })
  //               );
  //             });
  //           });
  //       }
  //     });
  // }

  setupQuotationSelectionListener() {
    this.addPermissionForm
      .get('purchaseOrderId')
      ?.valueChanges.subscribe((id: number) => {
        if (id) {
          this.financialService
            .getPurchaseOrdersById(id)
            .subscribe((res: any) => {
              const order = res.result;
              const purchaseRequestId = order.purchaseRequestId;
              this.financialService
                .getPurchaseRequestsById(purchaseRequestId)
                .subscribe((res: any) => {
                  const request = res.result;
                  console.log(request);
                  this.addPermissionForm.patchValue({
                    storeId: request.storeId,
                  });
                });
              console.log(order);

              this.addPermissionForm.patchValue({
                targetId: order.supplierId,
                notes: order.description || '',
              });
              this.items.clear();
              order.items.forEach((item: any) => {
                const group = this.fb.group({
                  itemId: [item.itemId, Validators.required],
                  quantity: [item.requestedQuantity || 1, Validators.required],
                  unitPrice: [item.unitPrice || 0, Validators.required],
                  totalPrice: [item.requestedQuantity * item.unitPrice],
                  notes: [''],
                  hasExpiryDate: [item.hasExpiryDate],
                  productionDate: [item.hasExpiryDate ? '' : null],
                  expiryDate: [item.hasExpiryDate ? '' : null],
                });
                this.items.push(group);
              });
            });
        }
      });
  }

  applyFilters() {
    this.total = this.adds.length;
  }
  resetFilters() {
    this.filterForm.reset();
    this.applyFilters();
  }

  //
  openDetailsModal(id: number) {
    this.financialService.getReceiptPermissionsById(id).subscribe(res => {
      if (res?.isSuccess) {
        this.selectedPermission = res.result;

        const modal = new (window as any).bootstrap.Modal(
          document.getElementById('receiptPermissionDetailsModal')
        );
        modal.show();
      }
    });
  }

  //
  getReceiptPermissions() {
    this.financialService
      .getReceiptPermissions(this.pagingFilterModel)
      .subscribe({
        next: (res: any) => {
          console.log('res', res)
          this.total = res.result.totalCount;
          this.adds = res.result.data;
          this.cdr.detectChanges();
          console.log('Results:', this.adds);
          console.log('total:', this.total);
        },
        error: (err) => {
          console.error('فشل جلب إذن الإستلام:', err);
        },
      });
  }
  //
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getReceiptPermissions();
  }


  getItems() {
    this.financialService
      .getItems(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        this.allItems = res.result.data;
        console.log('Items', this.allItems);
        this.total = res.count;
      });
  }
  getUnits() {
    this.financialService
      .getUnits(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        this.allUnits = res.result;
        console.log('Units', this.allUnits);
        this.total = res.count;
      });
  }
  getSuppliers() {
    this.financialService
      .getAllProviders(
        this.pagingFilterModelSelect.currentPage,
        this.pagingFilterModelSelect.pageSize,
        ''
      )
      .subscribe((res: any) => {
        this.suppliers = res.result.data;
        // console.log('Supps',this.suppliers);
        this.total = res.count;
      });
  }
  getStores() {
    this.financialService
      .getStores(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        this.stores = res.result;
        console.log('Stores', this.stores);
        this.total = res.count;
      });
  }
  getPurchaseRequests() {
    this.financialService
      .getPurchaseRequests(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        console.log('getPurchaseRequests', res);
        this.purchaseRequests = res.result.data;
        // console.log(this.purchaseRequests);
        this.total = res.count;
      });
  }
  getPurchaseOrders() {
    this.financialService
      .getPurchaseOrders(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        console.log('getPurchaseOrders', res);

        this.purchaseOrders = res.result.data.filter(
          (order: any) => !order.isDeleted
        );

        console.log('Orders:', this.purchaseOrders);
        this.total = res.count;
      });
  }

  filterChecked(filters: FilterModel[]) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = filters;
    if (filters.some((i) => i.categoryName == 'SearchText'))
      this.pagingFilterModel.searchText = filters.find(
        (i) => i.categoryName == 'SearchText'
      )?.itemValue;
    else this.pagingFilterModel.searchText = '';
    this.getItems();
  }
  //
  isEditMode: boolean = false;
  currentpurchaseOrderId: number | null = null;
  savedOrderData!: any;
  addNumber!: any;
  addPermission() {
    if (this.addPermissionForm.invalid) {
      this.addPermissionForm.markAllAsTouched();
      return;
    }

    const formData = this.addPermissionForm.value;

    const supplierName = this.getSupplierName(formData.targetId);
    const storeName = this.getStoreName(formData.storeId);

    const itemsWithNames = formData.items.map((item: any) => {
      const itemName = this.getItemName(item.id);
      const totalPrice = item.quantity * item.unitPrice;
      return { ...item, itemName, totalPrice };
    });

    const totalAmount = itemsWithNames.reduce(
      (sum, i) => sum + i.totalPrice,
      0
    );

    this.savedOrderData = {
      ...formData,
      supplierName,
      storeName,
      items: itemsWithNames,
      totalAmount,
    };
    console.log('PAYLOAD:', formData);

    if (this.isEditMode && this.currentpurchaseOrderId) {
      this.financialService
        .updateReceiptPermission(this.currentpurchaseOrderId, formData)
        .subscribe({
          next: () => this.getReceiptPermissions(),
          error: (err) => console.error('فشل التعديل:', err),
        });
    } else {
      this.financialService.addReceiptPermission(formData).subscribe({
        next: (res: any) => {
          const formData = this.addPermissionForm.value;
          console.log('Full Data:', res);
          console.log(formData);

          this.addNumber = res.results.number;
          console.log(this.addNumber);
          console.log(formData);
          if (
            !this.allItems?.length ||
            !this.stores?.length ||
            !this.suppliers?.length
          ) {
            console.error('Required data not loaded');
            return;
          }
          this.getReceiptPermissions();
          const supplier = this.getSupplierName(formData.targetId);
          const store = this.getStoreName(formData.storeId);

          const itemsWithNames = formData.items.map((item: any) => {
            const itemName = this.getItemName(item.id);
            const totalPrice = item.quantity * item.unitPrice;
            return { ...item, itemName, totalPrice };
          });

          const totalAmount = itemsWithNames.reduce(
            (sum, i) => sum + i.totalPrice,
            0
          );

          this.savedOrderData = {
            ...formData,
            supplierName: supplier,
            storeName: store,
            items: itemsWithNames,
            totalAmount,
            accountingGuidanceName: res.results.accountingGuidanceName,
            restrictionNumber: res.results.restrictionNumber,
            number: res.results.number,
          };

          this.printReceipt(this.savedOrderData);
          this.getReceiptPermissions();

          // this.addPermissionForm.reset();
          if (res.isSuccess === true) {
            this.toastrService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
          } else {
            this.toastrService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
            console.log(formData);
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          console.log(formData);
        },
      });
    }
  }

  permission!: any;
  editPermission(id: number) {
    this.isEditMode = true;
    this.currentpurchaseOrderId = id;

    this.financialService.getReceiptPermissionsById(id).subscribe({
      next: (data) => {
        this.permission = data.result;
        const itemsArray = this.addPermissionForm.get('items') as FormArray;
        itemsArray.clear();
        this.permission.items.forEach((item: any) => {
          itemsArray.push(
            this.fb.group({
              id: [item.id, Validators.required],
              quantity: [item.quantity, Validators.required],
              unitPrice: [item.unitPrice, Validators.required],
              totalPrice: [item.totalPrice, Validators.required],
            })
          );
        });
        this.addPermissionForm.patchValue({
          targetId: this.permission.targetId,
          documentNumber: this.permission.documentNumber,
          permissionDate: this.permission.permissionDate,
          notes: this.permission.notes,
          storeId: this.permission.storeId,
          purchaseOrderId: this.permission.purchaseOrderId,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addPermissionModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات إذن الإستلام:', err);
      },
    });
  }

  deletePermission(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من حذف إذن الإستلام؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteReceiptPermission(id).subscribe({
          next: () => {
            this.getReceiptPermissions();
          },
          error: (err) => {
            console.error('فشل حذف إذن الإستلام:', err);
          },
        });
      }
    });
  }
  restorePermission(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من استعادة إذن الإستلام؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteReceiptPermission(id).subscribe({
          next: () => {
            this.getReceiptPermissions();
          },
          error: (err) => {
            console.error('فشل استعادة إذن الإستلام:', err);
          },
        });
      }
    });
  }

  //

  getTotal(): number {
    return this.items.value.reduce(
      (sum: number, item: any) => sum + (+item.totalPrice || 0),
      0
    );
  }

  getItemName(id: number): string {
    const item = this.allItems?.find((i) => +i.id === +id);
    return item?.nameAr || '---';
  }

  getSupplierName(id: number): string {
    const supplier = this.suppliers?.find((s) => +s.id === +id);
    return supplier?.name || '---';
  }

  getStoreName(id: number): string {
    const store = this.stores?.find((s) => +s.id === +id);
    return store?.name || '---';
  }

  // printPermission() {
  //   this.data = this.addPermissionForm.value;
  //   setTimeout(() => {
  //     const printContents = this.printSection.nativeElement.innerHTML;
  //     const win = window.open('', '', 'width=900,height=1000');
  //     win?.document.write(`
  //       <html>
  //         <head>
  //           <title>طباعة إذن الإضافة</title>
  //         </head>
  //         <body>${printContents}</body>
  //       </html>
  //     `);
  //     win?.document.close();
  //     win?.print();
  //   }, 200);
  // }

  // printEntry() {
  //   this.data = this.addPermissionForm.value;
  //   setTimeout(() => {
  //       const printContents = this.printEntrySection.nativeElement.innerHTML;
  //       const win = window.open('', '', 'width=900,height=1000');
  //       win?.document.write(`
  //           <html>
  //               <head>
  //                   <title>طباعة القيد</title>
  //               </head>
  //               <body>${printContents}</body>
  //           </html>
  //       `);
  //       win?.document.close();
  //       win?.print();
  //   }, 200);
  // }

  // printAdditionPermission(): void {
  //   const element = document.getElementById('printSection');
  //   const opt = {
  //     margin: 0.5,
  //     filename: `إذن-إضافة-${this.addPermissionForm.value.documentNumber}.pdf`,
  //     image: { type: 'jpeg', quality: 0.98 },
  //     html2canvas: { scale: 2 },
  //     jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' }
  //   };

  //   html2pdf().from(element).set(opt).save();
  // }
  // printJournalEntry(): void {
  //   const element = document.getElementById('printEntrySection');
  //   const opt = {
  //     margin: 0.5,
  //     filename: `قيد-${this.addPermissionForm.value.documentNumber}.pdf`,
  //     image: { type: 'jpeg', quality: 0.98 },
  //     html2canvas: { scale: 2 },
  //     jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' }
  //   };

  //   html2pdf().from(element).set(opt).save();
  // }
  printJournal(data: any) {
    const element = document.getElementById('journalPrintArea');
    html2pdf()
      .set({
        margin: 0.5,
        filename: `قيد_رقم_${data.documentNumber}.pdf`,
        image: { type: 'jpeg', quality: 0.98 },
        html2canvas: { scale: 2 },
        jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' },
      })
      .from(element)
      .save()
      .then(() => {
        element.classList.add('d-none');
      })
      .catch((err) => {
        console.error('حدث خطأ أثناء الطباعة:', err);
        element.classList.add('d-none');
      });
  }

  printReceipt(data: any) {
    const element = document.getElementById('receiptPrintArea');
    html2pdf()
      .set({
        margin: 0.5,
        filename: `إذن_استلام_رقم_${this.addNumber || 'MC-2025-'}.pdf`,
        image: { type: 'jpeg', quality: 0.98 },
        html2canvas: { scale: 2 },
        jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' },
      })
      .from(element)
      .save()
      .then(() => {
        element.classList.add('d-none');
      })
      .catch((err) => {
        console.error('حدث خطأ أثناء الطباعة:', err);
        element.classList.add('d-none');
      });
  }
  //
  generateReceiptPermissionPDFById(id: number) {
    this.financialService.getReceiptPermissionsById(id).subscribe({
      next: (res: any) => {
        this.savedOrderData = res.result;
        console.log(this.savedOrderData);
        setTimeout(() => {
          const element = document.getElementById('reReceiptPrintArea');
          console.log(element);

          if (!element) return;
          document.body.classList.add('print-mode');
          if (element) {
            const opt = {
              margin: 0,
              filename:
                'إذن_استلام_رقم_ ' +
                this.savedOrderData.permissionNumber +
                '.pdf',
              image: { type: 'jpeg' as const, quality: 0.98 },
              html2canvas: { scale: 2 },
              jsPDF: {
                unit: 'in',
                format: 'a4',
                orientation: 'portrait' as const,
              },
            };
            html2pdf()
              .set(opt)
              .from(element)
              .save()
              .then(() => {
                document.body.classList.remove('print-mode');
                element.classList.add('d-none');
              })
              .catch(() => {
                document.body.classList.remove('print-mode');
                element.classList.add('d-none');
              });
          }
        }, 300);
      },
      error: (err) => {
        console.error('فشل تحميل بيانات إذن الإستلام:', err);
      },
    });
  }
  cleanUpBackdrop() {
    document.body.classList.remove('modal-open');
    const backdrops = document.querySelectorAll('.modal-backdrop');
    backdrops.forEach((b) => b.remove());
  }
  resetForm() {
    this.addPermissionForm.reset();
    this.items.clear();
    this.items.push(this.createItemGroup());
    this.isEditMode = false;
    this.currentpurchaseOrderId = null;
  }
}
