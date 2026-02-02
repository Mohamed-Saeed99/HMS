import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
declare var bootstrap: any;
import { FinancialService } from '../../../../Services/HMS/financial.service';
import { FilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';
import { MessageService } from 'primeng/api';
@Component({
  selector: 'app-items-group',
  templateUrl: './items-group.component.html',
  styleUrl: './items-group.component.css',
})
export class ItemsGroupComponent {
  TitleList = ['إعدادات النظام', 'إعدادات المخازن', 'مجموعات الأصناف'];
  filterForm!: FormGroup;
  itemGroup!: FormGroup;
  //
  itemGroups: any[] = [];
  mainGroups: any[] = [];
  total: number = 0;
  pagingFilterModel: any = {
    pageSize: 16,
    searchText: '',
    currentPage: 1,
  };
  //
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
    this.itemGroup = this.fb.group({
      mainGroupId: ['', Validators.required],
      name: ['', Validators.required],
      description: [],
    });
  }
  ngOnInit(): void {
    this.getItemGroups();
    this.getMainGroups();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm
      .get('Search')
      .valueChanges.pipe(debounceTime(300), distinctUntilChanged())
      .subscribe((searchText) => {
        this.pagingFilterModel.searchText = searchText;
        this.pagingFilterModel.currentPage = 1;
        this.getItemGroups();
      });
  }
  applyFilters() {
    this.total = this.itemGroups.length;
  }
  resetFilters() {
    this.filterForm.reset();
    this.applyFilters();
  }
  //
  openMainGroup(id: number) { }
  //
  getItemGroups() {
    this.financialService.getItemsGroups(this.pagingFilterModel).subscribe({
      next: (res: any) => {
        this.itemGroups = res.result;
        this.total = res.result.length;
        console.log('Item Groups:', this.itemGroups);
      },
    });
  }
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getItemGroups();
  }
  getMainGroups() {
    const requestModel = {
      searchText: this.pagingFilterModel.searchText,
      currentPage: this.pagingFilterModel.currentPage,
      pageSize: this.pagingFilterModel.pageSize,
      filterList: this.pagingFilterModel.filterList,
      filterType: this.pagingFilterModel.filterType,
      filterItems: this.pagingFilterModel.filterItems,
    };
    this.financialService.getMainGroups(requestModel).subscribe({
      next: (res) => {
        this.mainGroups = res.result;
        // this.total = res.totalCount;
        console.log('Main Groups:', this.mainGroups);
      },
    });
  }
  isEditMode: boolean = false;
  currentItemGroupId: number | null = null;

  addItemGroup() {
    if (this.itemGroup.invalid) {
      this.itemGroup.markAllAsTouched();
      return;
    }

    const formData = this.itemGroup.value;

    if (this.isEditMode && this.currentItemGroupId !== null) {
      this.financialService
        .updateItemsGroups(this.currentItemGroupId, formData)
        .subscribe({
          next: () => {
            this.getItemGroups();
            this.itemGroup.reset();
            this.isEditMode = false;
            this.currentItemGroupId = null;
            this.messageService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل المجموعة بنجاح',
            });
            setTimeout(() => {
              const modalElement = document.getElementById('addItemGropModal');
              if (modalElement) {
                const modalInstance = bootstrap.Modal.getInstance(modalElement);
                modalInstance?.hide();
              }
              this.resetFormOnClose();
            }, 1000);
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل التعديل',
              detail: 'فشل تعديل المجموعة',
            });
          },
        });
    } else {
      this.financialService.addItemsGroups(formData).subscribe({
        next: (res) => {
          console.log(res);
          console.log(this.itemGroup.value);
          if (res.isSuccess == true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة المجموعة بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة المجموعة',
            });
          }
          this.getItemGroups();
          this.itemGroup.reset();
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
            detail: 'فشل إضافة المجموعة',
          });
        },
      });
    }
  }
  itemGroupRow!: any;
  editItemGroup(id: number) {
    this.isEditMode = true;
    this.currentItemGroupId = id;

    this.financialService.getItemsGroupsById(id).subscribe({
      next: (data) => {
        this.itemGroupRow = data.result;
        this.itemGroup.patchValue({
          name: this.itemGroupRow.name,
          mainGroupId: this.itemGroupRow.mainGroupId,
          description: this.itemGroupRow.description,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addItemGropModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات المجموعة:', err);
      },
    });
  }
  deleteItemGroup(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل تريد حذف هذه المجموعة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteItemsGroups(id).subscribe({
          next: () => {
            this.getItemGroups();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف بنجاح',
              detail: 'تم حذف المجموعة بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الحذف',
              detail: 'فشل حذف المجموعة',
            });
          },
        });
      }
    });
  }

  restoreItemGroup(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل تريد استعادة هذه المجموعة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteItemsGroups(id).subscribe({
          next: () => {
            this.getItemGroups();
            this.messageService.add({
              severity: 'success',
              summary: 'تم استعادة بنجاح',
              detail: 'تم استعادة المجموعة بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الاستعادة:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الاستعادة',
              detail: 'فشل استعادة المجموعة',
            });
          },
        });
      }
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
    this.getItemGroups();
  }

  resetFormOnClose() {
    this.itemGroup.reset();
    this.isEditMode = false;
    this.currentItemGroupId = null;
  }
}
