import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
import { MessageService } from 'primeng/api';
import { FilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { FinancialService } from '../../../../Services/HMS/financial.service';
declare var bootstrap: any;

@Component({
  selector: 'app-providers',
  templateUrl: './providers.component.html',
  styleUrl: './providers.component.css',
})
export class ProvidersComponent {
  filterForm!: FormGroup;
  providerForm!: FormGroup;
  TitleList = ['المشتريات', 'الموردين'];
  isFilter: boolean = true;
  //
  providers: any[] = [];
  total: number = 0;
  accounts: any[] = [];
  pagingFilterModel: any = {
    pageSize: 16,
    currentPage: 1,
  };
  //
  isEditMode = false;
  currentProviderId: number | null = null;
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
    this.providerForm = this.fb.group({
      name: [null, Validators.required],
      address: [null, Validators.required],
      responsibleName1: [null, Validators.required],
      responsibleName2: [null],
      phone1: [
        null,
        [Validators.required, Validators.pattern('^\\+?[0-9]{11}$')],
      ],
      phone2: [null, [Validators.pattern('^\\+?[0-9]{11}$')]],
      taxNumber: [
        null,
        [Validators.required, Validators.pattern('^[0-9]{9}$')],
      ],
      email: ['', [Validators.required, Validators.email]],
      website: [null],
      notes: [null],
      paymentType: ['Cash', Validators.required],
      creditLimit: [null],
    });
  }
  ngOnInit(): void {
    this.loadAccounts();
    this.getProviders();
    this.userRole = sessionStorage.getItem('role');
  }
  getProviders() {
    this.financialService
      .getAllProviders(
        this.pagingFilterModel.currentPage,
        this.pagingFilterModel.pageSize,
        this.pagingFilterModel.searchText
      )
      .subscribe((res: any) => {
        this.providers = res.result.data;
        console.log(this.providers);

        this.total = res.result.totalCount;
      });
  }
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getProviders();
  }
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
  applyFilters() {
    this.total = this.providers.length;
  }
  resetFilters() {
    this.filterForm.reset();
    this.applyFilters();
  }
  //
  openMainGroup(id: number) { }
  //
  addProvider() {
    if (this.providerForm.invalid) {
      this.providerForm.markAllAsTouched();
      return;
    }

    const formData = this.providerForm.value;

    if (this.isEditMode && this.currentProviderId) {
      this.financialService
        .updateSupplier(this.currentProviderId, formData)
        .subscribe({
          next: () => {
            this.getProviders();
            this.providerForm.reset();
            this.isEditMode = false;
            this.currentProviderId = null;
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
          },
        });
    } else {
      this.financialService.addSupplier(formData).subscribe({
        next: (res: any) => {
          this.getProviders();
          this.providerForm.reset();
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
          console.log(err.error.errors);
        },
      });
    }
  }
  providerData!: any;
  editProvider(id: number) {
    this.isEditMode = true;
    this.currentProviderId = id;

    this.financialService.getSuppliersById(id).subscribe({
      next: (data: any) => {
        console.log(data);
        this.providerData = data.result;
        this.providerForm.patchValue(this.providerData);
        const modal = new bootstrap.Modal(
          document.getElementById('addProviderModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات المورد:', err);
      },
    });
  }
  deleteProvider(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من حذف هذا المورد؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteSupplier(id).subscribe({
          next: (res: any) => {
            this.getProviders();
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

  restoreProvider(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من استعادة هذا المورد؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteSupplier(id).subscribe({
          next: (res: any) => {
            this.getProviders();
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
    this.getProviders();
  }
  resetForm() {
    this.providerForm.reset();
    this.isEditMode = false;
    this.currentProviderId = null;
  }
}
