import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
import { FilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { FinancialService } from '../../../../Services/HMS/financial.service';
import { MessageService } from 'primeng/api';
export declare var bootstrap: any;

@Component({
  selector: 'app-stores',
  templateUrl: './stores.component.html',
  styleUrl: './stores.component.css',
})
export class StoresComponent {
  TitleList = ['إعدادات النظام', 'إعدادات المخازن', 'المخازن'];
  filterForm!: FormGroup;
  accountForm!: FormGroup;
  //
  items: any[] = [];
  total: number = 0;
  accounts: any[] = [];
  pagingFilterModel: any = {
    pageSize: 16,
    currentPage: 1,
  };
  isFilter: boolean = true;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private financialService: FinancialService,
    private messageService: MessageService
  ) {
    this.filterForm = this.fb.group({
      SearchText: [],
    });
    this.accountForm = this.fb.group({
      accountId: ['', Validators.required],
      name: ['', Validators.required],
      storeTypeId: ['', Validators.required],
    });
  }
  ngOnInit(): void {
    this.loadAccounts();
    this.getStores();
    this.getStoreTypes();
    this.userRole = sessionStorage.getItem('role');
  }
  applyFilters() {
    this.total = this.items?.length;
  }
  resetFilters() {
    this.filterForm.reset();
    this.applyFilters();
  }
  //
  openItem(id: number) { }
  loadAccounts() {
    this.financialService.getAllAccounts().subscribe((res) => {
      this.accounts = this.extractLeafAccounts(res.result);
      console.log(this.accounts);
    });
  }

  extractLeafAccounts(nodes: any[]): any[] {
    let result: any[] = [];

    for (const node of nodes) {
      if (node.isParent === false) {
        result.push(node);
      }
      if (node.children && node.children.length > 0) {
        result = result.concat(this.extractLeafAccounts(node.children));
      }
    }
    return result;
  }
  //
  isEditMode: boolean = false;
  currentStoreId: number | null = null;

  addStore() {
    if (this.accountForm.invalid) {
      this.accountForm.markAllAsTouched();
      return;
    }

    const formData = this.accountForm.value;

    if (this.isEditMode && this.currentStoreId !== null) {
      this.financialService
        .updateStore(this.currentStoreId, formData)
        .subscribe({
          next: () => {
            this.getStores();
            this.accountForm.reset();
            this.isEditMode = false;
            this.currentStoreId = null;
            this.messageService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل المخزن بنجاح',
            });
            setTimeout(() => {
              const modalElement = document.getElementById('addStoreModal');
              if (modalElement) {
                const modalInstance = bootstrap.Modal.getInstance(modalElement);
                modalInstance?.hide();
              }
              this.resetFormOnClose();
            }, 1000);
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
          },
        });
    } else {
      this.financialService.addStore(formData).subscribe({
        next: (res: any) => {
          this.getStores();
          this.accountForm.reset();
          if (res.isSuccess == true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة المخزن بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة المخزن',
            });
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  store!: any;
  editStore(id: number) {
    this.isEditMode = true;
    this.currentStoreId = id;

    this.financialService.getStoresById(id).subscribe({
      next: (data) => {
        this.store = data.result;
        this.accountForm.patchValue({
          name: this.store.name,
          accountId: this.store.accountId,
          storeTypeId: this.store.storeTypeId,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addStoreModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الخزنة:', err);
      },
    });
  }
  deleteStore(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل تريد حذف هذا المخزن؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteStore(id).subscribe({
          next: (res: any) => {
            this.getStores();
            if (res.isSuccess == true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم الحذف بنجاح',
                detail: 'تم حذف المخزن بنجاح',
              });
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل الحذف',
                detail: 'فشل حذف المخزن',
              });
            }
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
          },
        });
      }
    });
  }
  restoreStore(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل تريد استعادة هذا المخزن؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم،استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteStore(id).subscribe({
          next: (res: any) => {
            this.getStores();
            if (res.isSuccess == true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم الاستعادة بنجاح',
                detail: 'تم استعادة المخزن بنجاح',
              });
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل الاستعادة',
                detail: 'فشل استعادة المخزن',
              });
            }
          },
          error: (err) => {
            console.error('فشل الاستعادة:', err);
          },
        });
      }
    });
  }
  //
  filterChecked(filters: FilterModel[]) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = filters;
    if (filters.some((i) => i.categoryName == 'SearchText'))
      this.pagingFilterModel.searchText = filters.find(
        (i) => i.categoryName == 'SearchText'
      )?.itemValue;
    else this.pagingFilterModel.searchText = '';
    this.getStores();
  }
  getStores() {
    this.financialService
      .getStores(this.pagingFilterModel)
      .subscribe((res: any) => {
        this.items = res.result;
        this.total = res.result.length;
        console.log(this.items);
        this.applyFilters();
      });
  }
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getStores();
  }
  storeTypes!: any[];
  getStoreTypes() {
    this.financialService
      .getStoresTypes(this.pagingFilterModel)
      .subscribe((res: any) => {
        this.storeTypes = res.result;
        // this.total = res.totalCount;
        console.log(this.items);
        this.applyFilters();
      });
  }
  resetFormOnClose() {
    this.accountForm.reset();
    this.isEditMode = false;
    this.currentStoreId = null;
  }
}
