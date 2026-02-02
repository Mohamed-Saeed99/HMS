import { ChangeDetectorRef, Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormArray } from '@angular/forms';
import Swal from 'sweetalert2';
import { MessageService } from 'primeng/api';
import { PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { FinancialService } from '../../../../Services/HMS/financial.service';
export declare var bootstrap: any;
declare var html2pdf: any;

@Component({
  selector: 'app-offers',
  templateUrl: './offers.component.html',
  styleUrl: './offers.component.css',
})
export class OffersComponent {
  offers: any[] = [];
  pagingFilterModel: PagingFilterModel = {
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  pagingFilterModelForSelect: PagingFilterModel = {
    currentPage: 1,
    pageSize: 200,
    filterList: [],
  };
  total: number = 0;
  //
  offerForm!: FormGroup;
  requestForm!: FormGroup;
  isEditMode: boolean = false;
  currentOfferId: number | null = null;
  allItems: any[] = [];
  allSuppliers: any[] = [];
  allPurchaseRequests: any[] = [];
  //
  quotationData: any[] = [];
  supplierNames: any[] = [];
  uniqueItems: string[] = [];
  structuredTable: any[] = [];
  selectedPurchaseRequestId: number | null = null;
  //
  userRole: string | null = null;


  TitleList = ['المشتريات', 'عروض أسعار'];
  constructor(
    private financialService: FinancialService,
    private fb: FormBuilder,
    private toastrService: MessageService,
    private cdr: ChangeDetectorRef
  ) {
    this.offerForm = this.fb.group({
      quotationDate: [new Date().toISOString()],
      supplierId: [null, Validators.required],
      purchaseRequestId: [null, Validators.required],
      notes: [''],
      items: this.fb.array([this.createItemGroup()]),
    });

    this.requestForm = this.fb.group({
      purchaseRequestId: [null, Validators.required],
    });
  }
  createItemGroup(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      unitPrice: [0, [Validators.required, Validators.min(1)]],
      quantity: [0, [Validators.required, Validators.min(1)]],
      notes: [''],
    });
  }

  get items(): FormArray {
    return this.offerForm.get('items') as FormArray;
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
    this.getOffers();
    this.getItems();
    this.getSuppliers();
    this.getPurchaseRequests();
    //
    this.offerForm.get('purchaseRequestId')?.valueChanges.subscribe((id) => {
      if (id) {
        this.purchaseRequestSelected(id);
      }
    });
    this.userRole = sessionStorage.getItem('role');
  }
  getItems() {
    this.financialService
      .getItems(this.pagingFilterModelForSelect)
      .subscribe((res: any) => {
        this.allItems = res.result.data;
        // this.total = res.totalCount;
        console.log(this.allItems);
      });
  }

  getSuppliers() {
    this.financialService
      .getAllProviders(
        this.pagingFilterModelForSelect.currentPage,
        this.pagingFilterModelForSelect.pageSize,
        ''
      )
      .subscribe((res: any) => {
        this.allSuppliers = res.result.data;
        // this.total = res.totalCount;
        console.log(this.allSuppliers);
      });
  }

  getOffers() {
    this.financialService.getOffers(this.pagingFilterModel).subscribe({
      next: (res: any) => {
        this.offers = res.result.data;
        this.total = res.result.totalCount;

        console.log('Offers:', this.offers);
        console.log('Total Offers:', this.total);

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('فشل جلب العروض:', err);
      }
    });
  }
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getOffers();
  }


  getPurchaseRequests() {
    this.financialService
      .getapprovedPurchaseRequests(this.pagingFilterModelForSelect)
      .subscribe((res: any) => {
        console.log('getPurchaseRequests', res);
        this.allPurchaseRequests = res.result;
        // this.total = res.totalCount;
        console.log('Purchase Requests', this.allPurchaseRequests);
      });
  }


  applyFilters() {
    this.getOffers();
  }

  addOffer() {
    if (this.offerForm.invalid) {
      this.offerForm.markAllAsTouched();
      return;
    }

    const formData = this.offerForm.value;

    if (this.isEditMode && this.currentOfferId) {
      this.financialService
        .updateOffer(this.currentOfferId, formData)
        .subscribe({
          next: (res: any) => {
            this.getOffers();
            if (res.isSuccess === true) {
              this.toastrService.add({
                severity: 'success',
                summary: 'تم التعديل',
                detail: `${res.message}`,
              });
              // this.offerForm.reset();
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
      this.financialService.addOffer(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          this.getOffers();
          if (res.isSuccess === true) {
            this.toastrService.add({
              severity: 'success',
              summary: 'تمت الإضافة',
              detail: `${res.message}`,
            });
            // this.offerForm.reset();
          } else {
            this.toastrService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
          }
          // this.offerForm.reset();
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  order!: any;
  editOffer(id: number) {
    this.isEditMode = true;
    this.currentOfferId = id;

    this.financialService.getOffersById(id).subscribe({
      next: (data) => {
        this.order = data.result;
        const itemsArray = this.offerForm.get('items') as FormArray;
        itemsArray.clear();
        this.order.items.forEach((item: any) => {
          itemsArray.push(
            this.fb.group({
              itemId: [item.itemId ?? item.id, Validators.required],
              quantity: [item.quantity, Validators.required],
              unitPrice: [item.unitPrice, Validators.required],
              notes: [item.notes || ''],
            })
          );
        });
        this.offerForm.patchValue({
          purchaseRequestId: this.order.purchaseRequestId,
          supplierId: this.order.supplierId,
          notes: this.order.notes,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addOfferModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات عرض السعر:', err);
      },
    });
  }

  deleteOffer(id: number) {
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
        this.financialService.deleteOffer(id).subscribe({
          next: () => {
            this.getOffers();
          },
          error: (err) => {
            console.error('فشل حذف طلب الشراء:', err);
          },
        });
      }
    });
  }
  restoreOffer(id: number) {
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
        this.financialService.deleteOffer(id).subscribe({
          next: () => {
            this.getOffers();
          },
          error: (err) => {
            console.error('فشل استعادة طلب الشراء:', err);
          },
        });
      }
    });
  }
  //
  purchaseRequestSelected(id: number) {
    this.financialService.getPurchaseRequestsById(id).subscribe((res) => {
      const request = res.result;
      console.log(request);
      this.items.clear();
      request.items.forEach((item: any) => {
        this.items.push(
          this.fb.group({
            itemId: [item.itemId, Validators.required],
            quantity: [item.quantity, Validators.required],
            unitPrice: ['', Validators.required],
            notes: [item.notes || ''],
          })
        );
      });
      if (request.items.length === 0) {
        this.addItemRow();
      }
      this.offerForm.patchValue({
        notes: request.notes,
      });
    });
  }
  //
  purNumber!: number;
  quotationDate!: string;
  loadQuotationsByRequestId(purchaseRequestId: number) {
    this.selectedPurchaseRequestId = purchaseRequestId;

    this.financialService.getPriceQuotationById(purchaseRequestId).subscribe(
      (res: any) => {
        console.log(res);

        if (!res) {
          Swal.fire({
            icon: 'error',
            title: 'حدث خطأ',
            text: 'لا يوجد عروض أسعار لطلب الشراء المحدد',
            confirmButtonText: 'حسنًا',
            confirmButtonColor: '#3085d6',
          });
          return;
        }

        this.supplierNames = res.result.map((q) => q.supplierName);

        const allItemNames = res.result.flatMap((q) =>
          q.items.map((i: any) => i.name)
        );
        this.uniqueItems = Array.from(new Set(allItemNames));

        this.structuredTable = this.uniqueItems.map((itemName) => {
          const row: any = { name: itemName };

          res.result.forEach((quotation) => {
            const item = quotation.items.find((i: any) => i.name === itemName);

            row[quotation.supplierName] = {
              quantity: item?.quantity || 0,
              unitPrice: item?.unitPrice || 0,
              totalPrice: item?.totalPrice || 0,
              unit: item?.unit || '',
            };
          });

          return row;
        });

        const selectModalEl = document.getElementById('selectRequestModal');
        const selectModal = bootstrap.Modal.getInstance(selectModalEl!);
        selectModal?.hide();

        setTimeout(() => {
          document
            .querySelectorAll('.modal-backdrop')
            .forEach((el) => el.remove());

          document.body.classList.add('modal-open');

          const detailsModalEl = document.getElementById('requestDetailsModal');
          const detailsModal = new bootstrap.Modal(detailsModalEl!);
          detailsModal.show();
        }, 300);
      },
      (error) => {
        console.error('فشل تحميل عروض الأسعار:', error);
        Swal.fire('خطأ', 'حدث خطأ أثناء تحميل عروض الأسعار', 'error');
      }
    );
  }

  getTotalForSupplier(supplier: string): number {
    return this.structuredTable.reduce((sum, row) => {
      return sum + (row[supplier]?.totalPrice || 0);
    }, 0);
  }

  getWinningSupplier(): string {
    let min = Infinity;
    let winner = '';

    this.supplierNames.forEach((supplier) => {
      const total = this.getTotalForSupplier(supplier);
      if (total < min) {
        min = total;
        winner = supplier;
      }
    });

    return winner;
  }

  postPrice() {
    this.financialService
      .putPriceQutataion(this.selectedPurchaseRequestId, '')
      .subscribe({
        next: () => {
          this.getOffers();
        },
        error: (err) => {
          console.error('فشل حفظ العرض:', err);
        },
      });
  }

  getStatusName(type: string): string {
    const map: { [key: string]: string } = {
      Approved: 'تم الترسية',
      Pending: 'قيد الانتظار',
      Rejected: 'لم يتم الترسية',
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
  printOffersById(id: number) {
    this.financialService.getOffersById(id).subscribe({
      next: (res: any) => {
        const order = res.result;
        if (!order) {
          alert('لا توجد بيانات لهذا العرض');
          return;
        }

        // تعيين البيانات المطلوبة للـ HTML
        this.purNumber = order.quotationNumber || order.purchaseRequestNumber;
        this.quotationDate = order.quotationDate;
        this.supplierNames = [...new Set(order.items.map((i: any) => i.supplierName))];

        // بناء الجدول
        this.structuredTable = order.items.map((item: any) => ({
          nameAr: item.itemName,
          [item.supplierName]: {
            quantity: item.quantity,
            unitPrice: item.unitPrice,
          },
        }));

        // اجبار Angular على تحديث الـ DOM
        this.cdr.detectChanges();

        const wrapper = document.getElementById('printWrapper');
        const element = document.getElementById('printableOffers');
        if (!wrapper || !element) {
          console.error('عنصر الطباعة غير موجود');
          return;
        }

        wrapper.classList.remove('d-none');

        setTimeout(() => {
          html2pdf()
            .set({
              margin: 0.5,
              filename: 'تفريغ_العروض_طلب_شراء_رقم_' + this.purNumber + '.pdf',
              image: { type: 'jpeg', quality: 0.98 },
              html2canvas: { scale: 2 },
              jsPDF: { unit: 'in', format: 'a4', orientation: 'landscape' },
            })
            .from(element)
            .save()
            .finally(() => {
              wrapper.classList.add('d-none');
            });
        }, 100);
      },
      error: (err) => {
        console.error('فشل تحميل بيانات العرض:', err);
        alert('حدث خطأ أثناء تحميل بيانات العرض');
      },
    });
  }

  resetForm() {
    this.offerForm.reset();
    this.items.clear();
    this.items.push(this.createItemGroup());
    this.isEditMode = false;
    this.currentOfferId = null;
  }
  selectedOffer: any = null;

  openOfferDetails(order: any) {
    this.selectedOffer = order;
    console.log('order', order);

    const modal = new bootstrap.Modal(
      document.getElementById('offerDetailsModal')
    );
    modal.show();
  }
  submitPriceQuotation(id: number) {
    if (!id) {
      this.toastrService.add({
        severity: 'error',
        summary: 'فشل الإرسال',
        detail: 'لم يتم تحديد عرض السعر',
      });
      return;
    }

    this.financialService.submitPriceQuotation(id).subscribe({
      next: (res: any) => {
        if (res.isSuccess === true) {
          this.toastrService.add({
            severity: 'success',
            summary: 'تم الإرسال',
            detail: `${res.message}`,
          });

          if (this.selectedOffer?.id === id) {
            this.selectedOffer.isSubmitted = true;
          }

          this.getOffers();
        } else {
          this.toastrService.add({
            severity: 'error',
            summary: 'فشل الإرسال',
            detail: `${res.message}`,
          });
        }
      },
      error: (err) => {
        console.error('فشل الإرسال:', err);
        this.toastrService.add({
          severity: 'error',
          summary: 'فشل الإرسال',
          detail: 'حدث خطأ أثناء العملية',
        });
      },
    });
  }
  isFilter: boolean = true;
  onSearchInputChanged(filters: any[]) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = filters;

    const searchFilter = filters.find(f => f.categoryName === 'SearchText');
    this.pagingFilterModel.searchText = searchFilter ? searchFilter.itemValue : '';


    this.getOffers();
  }
}
