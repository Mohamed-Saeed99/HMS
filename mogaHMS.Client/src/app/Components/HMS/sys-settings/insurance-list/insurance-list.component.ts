import { ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { InsuranceService } from '../../../../Services/HMS/insurance.service';
import { InsuranceCompany } from '../../../../Models/HMS/insurance';
import { trigger, transition, style, animate } from '@angular/animations';
import { Router } from '@angular/router';
import { FilterModel, PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import Swal from 'sweetalert2';
import { MessageService } from 'primeng/api';
import html2pdf from 'html2pdf.js';
declare var bootstrap: any;

@Component({
  selector: 'app-insurance-list',
  templateUrl: './insurance-list.component.html',
  styleUrl: './insurance-list.component.css',
  animations: [
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('200ms ease-in', style({ opacity: 1 })),
      ]),
      transition(':leave', [
        animate('200ms ease-out', style({ opacity: 0 })),
      ])
    ])
  ],
})
export class InsuranceListComponent implements OnInit {
  filterForm!: FormGroup;
  TitleList = ['إعدادات النظام', 'وكلاء التأمين'];
  //
  insurnaces!: InsuranceCompany[];
  //
  pageSize = 16;
  currentPage = 1;
  total = 0;
  fixed = Math.ceil(this.total / this.pageSize);
  //
  selectedInsurance!: any;
  //
  isFilter = true;
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: []
  };
  //
  userRole: string | null = null;
  constructor(private fb: FormBuilder, private insuranceService: InsuranceService, private router: Router, private messageService: MessageService, private cdr: ChangeDetectorRef) {
    this.filterForm = this.fb.group({
      Search: ['', Validators.required],
    });
  }
  ngOnInit(): void {
    this.getAllInsurances();
    this.userRole = sessionStorage.getItem('role');
  }
  applyFilters() { }
  resetFilters() { }
  //
  getAllInsurances() {
    this.insuranceService
      .getAllInsurances(this.pagingFilterModel)
      .subscribe({
        next: (res: any) => {
          console.log('INSURANCES RESPONSE:', res);

          this.insurnaces = res.result.data;
          this.total = res.result.totalCount;

          console.log('INSURANCES:', this.insurnaces);
          console.log('TOTAL:', this.total);
        },
        error: (err) => {
          console.error('Error loading insurances:', err);
        }
      });
  }

  getInsuranceById(id: number) {
    this.insuranceService.getInsuranceById(id).subscribe({
      next: (res: any) => {
        console.log('SELECTED INSURANCE:', res.result);
        this.selectedInsurance = res.result;
      },
      error: (err) => {
      }
    })
  }
  openInsuranceModal(id: number) {
    this.getInsuranceById(id);
  }

  editInsurance(companyId: number): void {
    const modalElement = document.getElementById('insuranceModal');
    if (modalElement) {
      const modal = bootstrap.Modal.getInstance(modalElement);
      if (modal) {
        modal.hide();
      }
    }

    this.router.navigate(['hms/system-settings/insurance-companies/add-company', companyId]);
    setTimeout(() => {
      window.location.reload();
    }, 2);
  }
  //
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getAllInsurances();
  }
  printInsuranceById(id: number) {
    this.insuranceService.getInsuranceById(id).subscribe({
      next: (res: any) => {
        const insurance = res.result;
        if (!insurance) {
          alert('لا توجد بيانات لهذه الشركة');
          return;
        }

        this.selectedInsurance = insurance;
        this.cdr.detectChanges();

        setTimeout(() => {
          const element = document.getElementById('pdfContent');
          if (!element) {
            console.error('عنصر الطباعة غير موجود');
            return;
          }

          html2pdf()
            .set({
              margin: 0.5,
              filename: `تفاصيل_شركة_التأمين_${insurance.name}.pdf`,
              image: { type: 'jpeg', quality: 0.98 },
              html2canvas: { scale: 2 },
              jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' },
            })
            .from(element)
            .save();
        }, 100);
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الشركة:', err);
        alert('حدث خطأ أثناء تحميل بيانات الشركة');
      },
    });
  }

  exportToPDF() {
    const printContents = document.getElementById('pdfContent')?.innerHTML;
    const originalContents = document.body.innerHTML;
    document.body.innerHTML = printContents;
    window.print();
    document.body.innerHTML = originalContents;
  }
  filterChecked(filters: FilterModel[]) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = filters;
    if (filters.some(i => i.categoryName == 'SearchText'))
      this.pagingFilterModel.searchText = filters.find(i => i.categoryName == 'SearchText')?.itemValue;
    else
      this.pagingFilterModel.searchText = '';
    this.getAllInsurances();
  }
  deleteInsurance(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من حذف شركة التأمين؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.insuranceService.deleteInsurance(id).subscribe({
          next: (res: any) => {
            this.getAllInsurances();

            if (res.isSuccess) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم الحذف بنجاح',
                detail: 'تم حذف الشركة بنجاح',
              });
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل الحذف',
                detail: 'فشل حذف الشركة',
              });
            }
          },
          error: (err) => {
            console.error('فشل حذف شركة التأمين:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الحذف',
            });
          },
        });
      }
    });
  }
  restoreInsurance(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من استعادة شركة التأمين؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.insuranceService.deleteInsurance(id).subscribe({
          next: (res: any) => {
            this.getAllInsurances();
            if (res.isSuccess) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم الاستعادة بنجاح',
                detail: 'تم حذف الشركة بنجاح',
              });
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل الاستعادة',
                detail: 'فشل استعادة الشركة',
              });
            }
          },
          error: (err) => {
            console.error('فشل استعادة شركة التأمين:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الاستعادة',
            });
          },
        });
      }
    });
  }
  @ViewChild('insuranceModal') insuranceModalRef!: ElementRef;
  closeInsuranceModal() {
    const modalInstance =
      (window as any).bootstrap.Modal.getInstance(this.insuranceModalRef.nativeElement) ||
      new (window as any).bootstrap.Modal(this.insuranceModalRef.nativeElement);

    modalInstance.hide();
  }
}

