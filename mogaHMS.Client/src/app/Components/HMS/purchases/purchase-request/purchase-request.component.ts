import { AfterViewInit, ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
export declare var bootstrap: any;
import html2pdf from 'html2pdf.js';
import { MessageService } from 'primeng/api';
import { PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { FinancialService } from '../../../../Services/HMS/financial.service';
import { exactTodayValidator } from '../../../../validators/today-date.validator';
@Component({
  selector: 'app-purchase-request',
  templateUrl: './purchase-request.component.html',
  styleUrl: './purchase-request.component.css',
})
export class PurchaseRequestComponent implements OnInit, AfterViewInit {
  purchaseRequests: any[] = [];
  pagingFilterModel: PagingFilterModel = {
    currentPage: 1,
    pageSize: 16,
    filterList: [],
    searchText: '',
  };
  pagingFilterModelSelect: PagingFilterModel = {
    currentPage: 1,
    pageSize: 100,
    filterList: [],
    searchText: '',
  };
  total: number = 0;
  //
  purchaseRequestForm!: FormGroup;
  itemForm!: FormGroup;
  isEditMode: boolean = false;
  currentPurchaseRequestId: number | null = null;
  allItems: any[] = [];
  stores: any[] = [];
  groups: any[] = [];
  units: any[] = [];
  isFilter: boolean = true;
  //
  userRole: string | null = null;
  //
  userName = sessionStorage.getItem('fullName');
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
  constructor(
    private financialService: FinancialService,
    private fb: FormBuilder,
    private toastrService: MessageService,
    private cdr: ChangeDetectorRef
  ) {
    this.purchaseRequestForm = this.fb.group({
      // requestDate: [new Date().toISOString().substring(0, 10), [todayDateValidator]],
      requestDate: ['', [Validators.required, exactTodayValidator]],
      purpose: [null],
      storeId: [null, Validators.required],
      notes: [''],
      items: this.fb.array([this.createItemGroup()]),
    });

    this.itemForm = this.fb.group({
      nameAr: ['', Validators.required],
      nameEn: ['', Validators.required],
      unitId: [null, Validators.required],
      groupId: [null, Validators.required],
      orderLimit: [0],
      cost: [0],
      openingBalance: [0],
      salesTax: [0],
      price: [0],
      hasBarcode: [true],
      typeId: ['1'],
    });

    this.getGroups();
    this.getUnits();
  }
  onSearchInputChanged(filters: any[]) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = filters;

    const searchFilter = filters.find(f => f.categoryName === 'SearchText');
    this.pagingFilterModel.searchText = searchFilter ? searchFilter.itemValue : '';

    this.getpurchaseRequests();

  }


  createItemGroup(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      quantity: [0, [Validators.required, Validators.min(1)]],
      notes: [''],
    });
  }

  get items(): FormArray {
    return this.purchaseRequestForm.get('items') as FormArray;
  }

  addItemRow() {
    this.items.push(this.createItemGroup());
  }

  removeItemRow(index: number) {
    if (this.items?.length > 1) {
      this.items.removeAt(index);
    }
  }

  ngOnInit(): void {
    this.getpurchaseRequests();
    this.getItems();
    this.getStores();
    this.getGroups();
    this.getUnits();
    this.userRole = sessionStorage.getItem('role');
  }
  ngAfterViewInit() {
    const addItemModalEl = document.getElementById('addItemModal');

    addItemModalEl?.addEventListener('hidden.bs.modal', () => {
      const addPurchaseRequestModal = new bootstrap.Modal(
        document.getElementById('addPurchaseRequestModal')
      );
      addPurchaseRequestModal.show();
    });
  }

  getItems() {
    this.financialService
      .getItems(this.pagingFilterModel)
      .subscribe((res: any) => {
        console.log('items', res);
        this.allItems = res.result.data;
        // this.total = res.result.totalCount;
        console.log(this.allItems);
      });
  }

  getStores() {
    this.financialService.getStores(this.pagingFilterModel).subscribe(
      (res: any) => {
        console.log('stores', res);
        this.stores = res.result;
        // this.total = res.totalCount;
        console.log(this.stores);
      },
      (error) => {
        console.log(error);
      }
    );
  }

  getpurchaseRequests() {
    this.financialService.getPurchaseRequests(this.pagingFilterModel).subscribe({
      next: (res: any) => {
        console.log('Full API Response:', res);

        this.purchaseRequests = res.result.data;
        this.total = res.result.totalCount;

        console.log('Purchase Requests:', this.purchaseRequests);
        console.log('total:', this.total);


        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('فشل جلب طلبات الشراء:', err);
      }
    });
  }
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getpurchaseRequests();
  }


  getGroups() {
    this.financialService
      .getItemsGroups(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        this.groups = res.result.data;
        console.log(this.groups);
      });
  }
  getUnits() {
    this.financialService
      .getUnits(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        this.units = res.result.data;
        console.log(this.units);
      });
  }

  applyFilters() {
    this.getpurchaseRequests();
  }
  filterChecked(event: any) {
    console.log('Filter Changed Event:', event);
    this.pagingFilterModel.searchText =
      typeof event.searchText === 'string' ? event.searchText : '';
    this.pagingFilterModel.filterList = event.filterList || {};
    console.log('Updated Paging Filter Model:', this.pagingFilterModel);
    this.getpurchaseRequests();
  }
  purNumber!: number;
  purchaseRequestData!: any;
  addPurchaseRequest() {
    if (this.purchaseRequestForm.invalid) {
      this.purchaseRequestForm.markAllAsTouched();
      return;
    }

    const formData = this.purchaseRequestForm.value;

    if (this.isEditMode && this.currentPurchaseRequestId) {
      this.financialService
        .updatePurchaseRequest(this.currentPurchaseRequestId, formData)
        .subscribe({
          next: (res: any) => {
            if (res.isSuccess === true) {
              this.toastrService.add({
                severity: 'success',
                summary: 'تم التعديل',
                detail: `${res.message}`,
              });
              // this.CloseModal();
              this.getpurchaseRequests();
            } else {
              this.toastrService.add({
                severity: 'error',
                summary: 'فشل التعديل',
                detail: `${res.message}`,
              });
            }
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
          },
        });
    } else {
      this.financialService.addPurchaseRequest(formData).subscribe({
        next: (res: any) => {
          this.purNumber = res.result.requestNumber;
          this.purchaseRequestData = res.result;
          if (res.isSuccess === true) {
            this.toastrService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
            // this.CloseModal();
            this.getpurchaseRequests();
            this.generatePurchaseRequestPDF();
          } else {
            this.toastrService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
            console.log(res);
            console.log(formData);
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  request!: any;
  editPurchaseRequest(id: number) {
    this.isEditMode = true;
    this.currentPurchaseRequestId = id;

    this.financialService.getPurchaseRequestsById(id).subscribe({
      next: (data) => {
        this.request = data.result;
        console.log(this.request);
        this.purchaseRequestForm.patchValue({
          purpose: this.request.purpose,
          storeId: this.request.storeId,
          notes: this.request.notes,
          items: this.request.items,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addPurchaseRequestModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات طلب الشراء:', err);
      },
    });
  }
  deletePurchaseRequest(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من حذف طلب الشراء؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deletePurchaseRequest(id).subscribe({
          next: () => {
            this.getpurchaseRequests();
          },
          error: (err) => {
            console.error('فشل حذف طلب الشراء:', err);
          },
        });
      }
    });
  }
  restorePurchaseRequest(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من استعادة طلب الشراء؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deletePurchaseRequest(id).subscribe({
          next: () => {
            this.getpurchaseRequests();
          },
          error: (err) => {
            console.error('فشل استعادة طلب الشراء:', err);
          },
        });
      }
    });
  }
  //
  getStatusName(type: string): string {
    const map: { [key: string]: string } = {
      Approved: 'تم الموافقة',
      Pending: 'قيد الانتظار',
      Rejected: 'مرفوض',
    };
    return map[type] || type;
  }
  getStatusColor(type: string): string {
    const map: { [key: string]: string } = {
      Approved: '#198654',
      Pending: '#FFA500',
      Rejected: '#dc3545',
    };
    return map[type] || '#000000';
  }
  //
  getItemName(itemId: number | string): string {
    const item = this.allItems?.find((i) => i.id == itemId);
    return item ? item.name : '—';
  }

  getStoreName(storeId: number | string): string {
    const store = this.stores?.find((s) => s.id == storeId);
    return store ? store.name : '—';
  }

  generatePurchaseRequestPDF() {
    const element = document.getElementById('printablePurchaseRequest');
    if (!element) return;
    element.classList.remove('d-none');
    html2pdf()
      .set({
        margin: 10,
        filename: `طلب-شراء-${this.purNumber}.pdf`,
        html2canvas: { scale: 2 },
        jsPDF: { orientation: 'portrait' },
      })
      .from(element)
      .save()
      .then(() => {
        element.classList.add('d-none');
      });
  }
  generatePurchaseRequestPDFById(id: number) {
    this.financialService.getPurchaseRequestsById(id).subscribe({
      next: (res: any) => {
        const request = res.result;

        if (!request) return;

        this.purchaseRequestForm.patchValue({
          requestDate: request.requestDate,
          storeId: request.storeId,
          purpose: request.purpose,
          notes: request.notes,
          items: request.items,
        });

        this.purNumber = request.requestNumber;

        setTimeout(() => {
          const element = document.getElementById('printablePurchaseRequest');
          if (!element) return;

          element.classList.remove('d-none');
          html2pdf()
            .set({
              margin: 10,
              filename: `طلب-شراء-${this.purNumber}.pdf`,
              html2canvas: { scale: 2 },
              jsPDF: { orientation: 'portrait' },
            })
            .from(element)
            .save()
            .then(() => {
              element.classList.add('d-none');
            });
        }, 100);
      },
      error: (err) => {
        console.error('فشل تحميل الطلب للطباعة:', err);
      },
    });
  }
  currentItemId!: number;
  addItem() {
    if (this.itemForm.invalid) {
      this.itemForm.markAllAsTouched();
      return;
    }
    const rawForm = this.itemForm.value;
    const formData = {
      nameAr: rawForm.nameAr,
      nameEn: rawForm.nameEn,
      unitId: rawForm.unitId,
      groupId: Number(rawForm.groupId),
      orderLimit: Number(rawForm.orderLimit),
      cost: Number(rawForm.cost),
      openingBalance: Number(rawForm.openingBalance),
      salesTax: Number(rawForm.salesTax),
      price: Number(rawForm.price),
      hasBarcode: rawForm.hasBarcode === true || rawForm.hasBarcode === 'true',
      typeId: Number(rawForm.typeId),
    };
    if (this.isEditMode && this.currentItemId) {
      this.financialService.updateItem(this.currentItemId, formData).subscribe({
        next: (res) => {
          console.log('تم تعديل الصنف:', res);
          this.getItems();
          this.itemForm.reset();
          this.isEditMode = false;
          this.currentItemId = null;
        },
        error: (err) => {
          console.error('خطأ أثناء التعديل:', err);
        },
      });
    } else {
      this.financialService.addItem(formData).subscribe({
        next: (res) => {
          console.log('تم إضافة الصنف:', res);
          this.getItems();
          const addItemModal = document.getElementById('addItemModal');
          const bootstrapModal = bootstrap.Modal.getInstance(addItemModal);
          bootstrapModal.hide();
          this.itemForm.reset();
          addItemModal?.addEventListener(
            'hidden.bs.modal',
            () => {
              const purchaseModalEl = document.getElementById(
                'addPurchaseRequestModal'
              );
              const purchaseModal = new bootstrap.Modal(purchaseModalEl);
              purchaseModal.show();
            },
            { once: true }
          );
        },
        error: (err) => {
          console.error('خطأ أثناء الإضافة:', err);
        },
      });
    }
  }
  itemRes: any;
  editItem(id: number) {
    this.isEditMode = true;
    this.currentItemId = id;
    this.financialService.getItemsById(id).subscribe({
      next: (itemData: any) => {
        console.log(itemData);
        this.itemRes = itemData.results;
        this.itemForm.patchValue({
          nameAr: this.itemRes.nameAr,
          nameEn: this.itemRes.nameEn,
          unitId: this.itemRes.unitId,
          groupId: this.itemRes.groupId,
          orderLimit: this.itemRes.orderLimit,
          cost: this.itemRes.cost,
          openingBalance: this.itemRes.openingBalance,
          salesTax: this.itemRes.salesTax,
          price: this.itemRes.price,
          hasBarcode: this.itemRes.hasBarcode,
          typeId: this.itemRes.typeId,
        });
        // this.CloseModal();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الصنف:', err);
      },
    });
  }

  CloseModal() {
    const modalElement = document.getElementById('CalcSalariesModal');
    const modal = bootstrap.Modal.getInstance(modalElement!);
    if (modal) {
      modal.hide();
      modal.dispose();
    }
    document.querySelectorAll('.modal-backdrop').forEach((b) => b.remove());
    document.body.classList.remove('modal-open');
    document.body.style.overflow = '';
    document.body.style.paddingRight = '';
  }
  resetForm() {
    this.purchaseRequestForm.reset();
    this.items.clear();
    this.items.push(this.createItemGroup());
    this.isEditMode = false;
    this.currentPurchaseRequestId = null;
  }
  selectedPurchaseRequest: any = null;

  openPurchaseRequestDetails(order: any) {
    this.selectedPurchaseRequest = order;

    // افتح المودال باستخدام Bootstrap JS
    const modal = new bootstrap.Modal(
      document.getElementById('purchaseRequestDetailsModal')
    );
    modal.show();
  }
  approvePurchaseRequest(id: number) {
    if (!id) {
      this.toastrService.add({
        severity: 'error',
        summary: 'فشل الاعتماد',
        detail: 'لم يتم تحديد طلب الشراء',
      });
      return;
    }

    this.financialService.approvePurchaseRequest(id).subscribe({
      next: (res: any) => {
        if (res.isSuccess === true) {
          this.toastrService.add({
            severity: 'success',
            summary: 'تم الاعتماد',
            detail: `${res.message}`,
          });

          if (this.selectedPurchaseRequest?.id === id) {
            this.selectedPurchaseRequest.isApproved = true;
          }

          this.getpurchaseRequests();
        } else {
          this.toastrService.add({
            severity: 'error',
            summary: 'فشل الاعتماد',
            detail: `${res.message}`,
          });
        }
      },
      error: (err) => {
        console.error('فشل الاعتماد:', err);
        this.toastrService.add({
          severity: 'error',
          summary: 'فشل الاعتماد',
          detail: 'حدث خطأ أثناء العملية',
        });
      },
    });
  }
}
