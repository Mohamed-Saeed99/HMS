import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
import { FilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { FinancialService } from '../../../../Services/HMS/financial.service';
import { MessageService } from 'primeng/api';
declare var bootstrap: any;

@Component({
  selector: 'app-stores-types',
  templateUrl: './stores-types.component.html',
  styleUrl: './stores-types.component.css',
})
export class StoresTypesComponent {
  TitleList = ['إعدادات النظام', 'إعدادات المخازن', 'أنواع المخازن'];
  filterForm!: FormGroup;
  stotreTypeForm!: FormGroup;
  //
  items: any[] = [];
  total: number = 0;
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
    this.stotreTypeForm = this.fb.group({
      name: ['', Validators.required],
    });
  }
  ngOnInit(): void {
    this.getStoresTypes();
    this.userRole = sessionStorage.getItem('role');
  }
  applyFilters() {
    this.total = this.items.length;
  }
  resetFilters() {
    this.filterForm.reset();
    this.applyFilters();
  }
  //
  openItem(id: number) { }
  //
  isEditMode: boolean = false;
  currentStoreTypeId: number | null = null;

  addStoreType() {
    if (this.stotreTypeForm.invalid) {
      this.stotreTypeForm.markAllAsTouched();
      return;
    }

    const formData = this.stotreTypeForm.value;

    if (this.isEditMode && this.currentStoreTypeId !== null) {
      this.financialService
        .updateStoreType(this.currentStoreTypeId, formData)
        .subscribe({
          next: () => {
            this.getStoresTypes();
            this.stotreTypeForm.reset();
            this.isEditMode = false;
            this.currentStoreTypeId = null;
            this.messageService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل الوحدة بنجاح',
            });
            setTimeout(() => {
              const modalElement = document.getElementById('addStoretypeModal');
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
      this.financialService.addStoreType(formData).subscribe({
        next: (res: any) => {
          this.getStoresTypes();
          this.stotreTypeForm.reset();
          if (res.isSuccess == true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة الوحدة بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة الوحدة',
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
  editStoreType(id: number) {
    this.isEditMode = true;
    this.currentStoreTypeId = id;

    this.financialService.getStoresTypesById(id).subscribe({
      next: (data) => {
        console.log('Data', data);
        this.store = data.result;
        this.stotreTypeForm.patchValue({
          name: this.store.name,
          accountCode: this.store.accountCode,
          branchId: this.store.branchId,
          currency: this.store.currency,
          openingBalance: this.store.openingBalance,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addStoretypeModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات النوع:', err);
      },
    });
  }
  deleteStoreType(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل تريد حذف هذا النوع؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteStoreType(id).subscribe({
          next: (res: any) => {
            this.getStoresTypes();
            if (res.isSuccess == true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم الحذف بنجاح',
                detail: 'تم حذف النوع بنجاح',
              });
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل الحذف',
                detail: 'فشل حذف النوع',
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
  restoreStoreType(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل تريد استعادة هذا النوع؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteStoreType(id).subscribe({
          next: (res: any) => {
            this.getStoresTypes();
            if (res.isSuccess == true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم الاستعادة بنجاح',
                detail: 'تم استعادة النوع بنجاح',
              });
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل الاستعادة',
                detail: 'فشل استعادة النوع',
              });
            }
          },
          error: (err) => {
            console.error('فشل استعادة:', err);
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
    this.getStoresTypes();
  }
  getStoresTypes() {
    this.financialService
      .getStoresTypes(this.pagingFilterModel)
      .subscribe((res: any) => {
        console.log('res', res);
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
    this.getStoresTypes();
  }

  resetFormOnClose() {
    this.stotreTypeForm.reset();
    this.isEditMode = false;
    this.currentStoreTypeId = null;
  }
}
