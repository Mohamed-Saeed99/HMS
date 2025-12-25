import { ChangeDetectorRef, Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormArray } from '@angular/forms';
import Swal from 'sweetalert2';
import { MessageService } from 'primeng/api';
import { PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { FinancialService } from '../../../../Services/HMS/financial.service';
export declare var bootstrap: any;
declare var html2pdf: any;

@Component({
  selector: 'app-purchase-order',
  templateUrl: './purchase-order.component.html',
  styleUrl: './purchase-order.component.css',
})
export class PurchaseOrderComponent {
  purchaseOrders: any[] = [];
  pagingFilterModel: PagingFilterModel = {
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  pagingFilterModelSelect: PagingFilterModel = {
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  total: number = 0;
  //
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
  userName =
    sessionStorage.getItem('firstName') +
    ' ' +
    sessionStorage.getItem('lastName');
  purchaseOrderForm!: FormGroup;
  isEditMode: boolean = false;
  currentPurchaseRequestId: number | null = null;
  allItems: any[] = [];
  allSuppliers: any[] = [];
  TitleList = ['المشتريات', 'أوامر توريد '];
  //
  approvedPrices!: any;
  purchaseRequests: any[] = [];

  constructor(
    private financialService: FinancialService,
    private fb: FormBuilder,
    private toastrService: MessageService,
    private cdr: ChangeDetectorRef
  ) {
    this.purchaseOrderForm = this.fb.group({
      orderDate: [new Date().toISOString()],
      purchaseRequestId: [null, Validators.required],
      supplierId: [null, Validators.required],
      description: [''],
      items: this.fb.array([this.createItemGroup()]),
    });
  }
  createItemGroup(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      unitId: [null, Validators.required],
      requestedQuantity: [0, [Validators.required, Validators.min(1)]],
      unitPrice: [0, [Validators.required, Validators.min(1)]],
      totalPrice: [0, [Validators.required, Validators.min(1)]],
    });
  }

  get items(): FormArray {
    return this.purchaseOrderForm.get('items') as FormArray;
  }

  addItemRow() {
    this.items.push(this.createItemGroup());
  }

  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }

  ngOnInit(): void {
    this.getItems();
    this.getSuppliers();
    this.getPurchaseRequests();
    this.getPriceQutations();
    this.getpurchaseOrders();
    // this.purchaseOrderForm.get('priceQuotationId')?.valueChanges.subscribe((id: number) => {
    //   if (id) {
    //     this.financialService.getOffersById(id).subscribe((res: any) => {
    //       const price = res.results;
    //       console.log(price);
    //       this.purchaseOrderForm.patchValue({
    //         supplierId: price.supplierId,
    //         description: price.notes
    //       });

    //       this.items.clear();
    //       price.items.forEach((item: any) => {
    //         this.items.push(this.fb.group({
    //           itemId: [item.id],
    //           requestedQuantity: [item.quantity],
    //           unitPrice: [item.unitPrice],
    //           totalPrice : [item.total]
    //         }));
    //       });
    //     });

    //   }
    // });
  }
  getItems() {
    this.financialService
      .getItems(this.pagingFilterModel)
      .subscribe((res: any) => {
        this.allItems = res.result.data;
        this.total = res.totalCount;
        console.log('allItems', this.allItems);
        this.setupQuotationSelectionListener();
      });
  }
  purchaseRequestNumber!: any;
  setupQuotationSelectionListener() {
    this.purchaseOrderForm
      .get('purchaseRequestId')
      ?.valueChanges.subscribe((id: number) => {
        if (id) {
          this.financialService
            .getPurchaseRequestsById(id)
            .subscribe((res: any) => {
              console.log('setupQuotationSelectionListener', res);
              const price = res.result.priceQuotation;
              this.purchaseRequestNumber = price.purchaseRequestNumber;
              console.log('price', price);
              this.purchaseOrderForm.patchValue({
                supplierId: price.supplierId,
                description: price.notes,
              });

              this.items.clear();
              price.items.forEach((item: any) => {
                this.items.push(
                  this.fb.group({
                    itemId: [item.id || item.itemId],
                    name: [item.name],
                    requestedQuantity: [item.quantity],
                    unitPrice: [item.unitPrice],
                    totalPrice: [price.totalAmount],
                  })
                );
                console.log('items', this.items.value);
              });
            });
        }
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
        console.log('allSuppliers', res);
        this.allSuppliers = res.result.data;
        this.total = res.totalCount;
      });
  }
  getPurchaseRequests() {
    this.financialService
      .getPurchaseRequests(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        console.log('purchaseRequests', res);
        this.purchaseRequests = res.result.data;
        this.total = res.totalCount;
        console.log('this.purchaseRequests', this.purchaseRequests);
      });
  }
  getpurchaseOrders() {
    this.financialService
      .getPurchaseOrders(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        console.log('purchaseOrders', res);
        this.purchaseOrders = res.result.data;
        this.total = res.totalCount;
        console.log('this.purchaseOrders', this.purchaseOrders);
      });
  }

  getPriceQutations() {
    this.financialService.getApprovedPriceQutations().subscribe({
      next: (res) => {
        console.log('approvedPrices', res);
        this.approvedPrices = res.results;
        console.log('Approved : ', this.approvedPrices);
      },
    });
  }

  onPageChange(event: any) {
    this.pagingFilterModel.currentPage = event.page;
    this.pagingFilterModel.pageSize = event.itemsPerPage;
    this.applyFilters();
  }

  applyFilters() {
    this.getpurchaseOrders();
  }
  savedOrderData: any;
  purNumber: number;
  addPurchaseorder() {
    if (this.purchaseOrderForm.invalid) {
      this.purchaseOrderForm.markAllAsTouched();
      return;
    }

    const formData = this.purchaseOrderForm.value;

    if (this.isEditMode && this.currentPurchaseRequestId) {
      this.financialService
        .updatePurchaseOrder(this.currentPurchaseRequestId, formData)
        .subscribe({
          next: () => {
            this.getpurchaseOrders();
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
          },
        });
    } else {
      this.financialService.addPurchaseOrder(formData).subscribe({
        next: (res: any) => {
          if (res.isSuccess) {
            this.purNumber = res.result;
            this.buildStructuredTable();
            console.log('Structured Table:', this.structuredTable);
            console.log('Purchase Request Number:', this.purchaseRequestNumber);
            this.printOffers();
            this.getpurchaseOrders();
            this.toastrService.add({
              severity: 'success',
              summary: 'تم الحفظ',
              detail: `${res.message}`,
            });
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  order!: any;
  editPurchaseorder(id: number) {
    this.isEditMode = true;
    this.currentPurchaseRequestId = id;

    this.financialService.getPurchaseOrdersById(id).subscribe({
      next: (data) => {
        this.order = data.result;
        console.log(this.order);
        const itemsArray = this.purchaseOrderForm.get('items') as FormArray;
        itemsArray.clear();
        this.order.items.forEach((item: any) => {
          itemsArray.push(
            this.fb.group({
              itemId: [item.itemId ?? item.id, Validators.required],
              requestedQuantity: [
                item.requestedQuantity ?? item.quantity,
                Validators.required,
              ],
              unitPrice: [item.unitPrice, Validators.required],
              totalPrice: [
                item.totalPrice ?? item.unitPrice * item.requestedQuantity,
                Validators.required,
              ],
            })
          );
        });
        this.purchaseOrderForm.patchValue({
          purchaseRequestId: this.order.purchaseRequestId,
          supplierId: this.order.supplierId,
          notes: this.order.notes,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addPurchaseorderModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات طلب الشراء:', err);
      },
    });
  }
  deletePurchaseorder(id: number) {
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
        this.financialService.deletePurchaseOrder(id).subscribe({
          next: () => {
            this.getpurchaseOrders();
          },
          error: (err) => {
            console.error('فشل حذف طلب الشراء:', err);
          },
        });
      }
    });
  }
  restorePurchaseorder(id: number) {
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
        this.financialService.deletePurchaseOrder(id).subscribe({
          next: () => {
            this.getpurchaseOrders();
          },
          error: (err) => {
            console.error('فشل استعادة طلب الشراء:', err);
          },
        });
      }
    });
  }
  //
  structuredTable: any[] = [];
  buildStructuredTable() {
    const items = this.purchaseOrderForm.value.items || [];
    this.structuredTable = items.map((item: any) => ({
      nameAr: this.getItemNameById(item.itemId),
      quantity: item.requestedQuantity,
      unitPrice: item.unitPrice,
      totalPrice: item.totalPrice,
    }));
  }
  onQuotationChange() {
    this.buildStructuredTable();
  }

  get selectedQuotation() {
    if (!this.approvedPrices || !Array.isArray(this.approvedPrices))
      return null;
    return this.approvedPrices.find(
      (q) => q.id === this.purchaseOrderForm.value.priceQuotationId
    );
  }

  get selectedSupplier() {
    if (!this.allSuppliers || !Array.isArray(this.allSuppliers)) return null;
    return this.allSuppliers.find(
      (s) => s.id === this.purchaseOrderForm.value.supplierId
    );
  }

  getItemNameById(id: number) {
    return this.allItems.find((x) => x.id === id)?.nameAr || '';
  }

  getTotalOrderPrice(): number {
    const total =
      this.structuredTable?.reduce(
        (acc, item) => acc + (+item.totalPrice || 0),
        0
      ) || 0;
    return total;
  }

  printOffers() {
    const element = document.getElementById('printablePurchaseOrder');
    if (!element) {
      console.error('العنصر غير موجود');
      return;
    }
    element.style.display = 'block';
    const opt = {
      margin: 0.5,
      filename: 'أمر_توريد_رقم_ ' + this.purNumber + '.pdf',
      image: { type: 'jpeg', quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' },
    };
    html2pdf()
      .set(opt)
      .from(element)
      .save()
      .then(() => {
        element.style.display = 'none';
      })
      .catch((err) => {
        console.error('حدث خطأ أثناء توليد PDF:', err);
        element.style.display = 'none';
      });
  }
  quotationRequestNumberForPrint: string = '';
  supplierNameForPrint: string = '';
  generatePurchaseOrderPDFById(orderId: number) {
    this.financialService.getPurchaseOrdersById(orderId).subscribe(
      (res: any) => {
        const data = res?.result;
        if (!data) {
          alert('لا يوجد بيانات لأمر الشراء');
          return;
        }

        this.purchaseOrderForm.patchValue({
          orderDate: data.orderDate,
          description: data.description,
        });

        this.purNumber = data.orderNumber;
        this.supplierNameForPrint = data.supplierName;
        this.quotationRequestNumberForPrint = data.purchaseRequestNumber;
        this.structuredTable = data.items.map((item: any) => ({
          nameAr: item.itemName,
          quantity: item.requestedQuantity,
          unitPrice: item.unitPrice,
          totalPrice: item.totalPrice,
        }));

        this.cdr.detectChanges();

        setTimeout(() => {
          const element = document.getElementById('rePrintablePurchaseOrder');
          if (!element) {
            console.error('عنصر أمر الشراء غير موجود');
            return;
          }

          element.classList.remove('d-none');

          html2pdf()
            .set({
              margin: 0.5,
              filename: `أمر_توريد_رقم_${this.purNumber}.pdf`,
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
        }, 200);
      },
      (err) => {
        console.error('فشل تحميل أمر الشراء للطباعة:', err);
        alert('حدث خطأ أثناء تحميل أمر الشراء.');
      }
    );
  }
  resetForm() {
    this.purchaseOrderForm.reset();
    this.items.clear();
    this.items.push(this.createItemGroup());
    this.isEditMode = false;
    this.currentPurchaseRequestId = null;
  }

  selectedOrder: any = null;

  openDetailsModal(order: any) {
    console.log('ORDER CLICKED:', order);

    this.selectedOrder = order;

    const modal = new bootstrap.Modal(
      document.getElementById('purchaseOrderDetailsModal') as HTMLElement
    );
    modal.show();
  }

  isFilter: boolean = true;
  onSearchInputChanged(filters: any[]) {
    this.pagingFilterModelSelect.currentPage = 1;
    this.pagingFilterModelSelect.filterList = filters;

    const searchFilter = filters.find(f => f.categoryName === 'SearchText');
    this.pagingFilterModelSelect.searchText = searchFilter ? searchFilter.itemValue : '';

    this.getpurchaseOrders();
  }

}
