import { trigger, transition, style, animate } from '@angular/animations';
import {
  ChangeDetectorRef,
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  ViewChild,
} from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { StaffService } from '../../../../Services/HMS/staff.service';
import { Subject, debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';
import { FilterModel, PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import html2pdf from 'html2pdf.js';
import { Router } from '@angular/router';
import { MessageService } from 'primeng/api';

declare var bootstrap: any;
@Component({
  selector: 'app-staff-list',
  templateUrl: './staff-list.component.html',
  styleUrl: './staff-list.component.css',
  animations: [
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('200ms ease-in', style({ opacity: 1 })),
      ]),
      transition(':leave', [animate('200ms ease-out', style({ opacity: 0 }))]),
    ]),
  ],
})
export class StaffListComponent implements OnInit, OnDestroy {
  @ViewChild('employeeDetailsPDF', { static: false })
  employeeDetailsPDF!: ElementRef;

  TitleList = ['الموارد البشرية', 'بيانات الموظفين', 'الموظفين'];
  employees: any[] = [];
  employeesData: any[] = [];
  filterForm: FormGroup;
  pageSize = 16;
  currentPage = 1;
  pagingFilterModel: PagingFilterModel = {
    currentPage: 1,
    pageSize: 16,
    filterList: [],
    searchText: '',
  };
  total = 0;
  fixed = 0;
  selectedEmployee: any;
  isFilter = true;
  private destroy$ = new Subject<void>();
  //
  userRole: string | null = null;

  constructor(
    private staffService: StaffService,
    private fb: FormBuilder,
    private router: Router,
    private messageService: MessageService,
    private cdr: ChangeDetectorRef
  ) {
    this.filterForm = this.fb.group({
      Search: [''],
      Type: [''],
    });
  }

  ngOnInit(): void {
    // this.getCounts();
    this.setupRealTimeSearch();
    this.getEmployees();
    this.userRole = sessionStorage.getItem('role');
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  setupRealTimeSearch() {
    this.filterForm
      .get('Search')
      ?.valueChanges.pipe(
        debounceTime(500),
        distinctUntilChanged(),
        takeUntil(this.destroy$)
      )
      .subscribe(() => {
        this.currentPage = 1;
        this.getEmployees();
      });

    this.filterForm
      .get('Type')
      ?.valueChanges.pipe(
        debounceTime(500),
        distinctUntilChanged(),
        takeUntil(this.destroy$)
      )
      .subscribe(() => {
        this.currentPage = 1;
        this.getEmployees();
      });
  }

  applyFilters(filter: FilterModel[]) {
    let search = filter[0]?.itemValue ?? '';
    this.filterForm.patchValue({ Search: search, Type: '' });
    this.currentPage = 1;
    this.getEmployees();
  }

  resetFilters() {
    this.filterForm.reset({ Search: '', Type: '' });
    this.currentPage = 1;
    this.getEmployees();
  }

  openStaffModal(id: number) {
    this.getEmployeeById(id);
  }

  getEmployeeColor(type: string): string {
    if (!this.employeesData || !type) {
      return 'linear-gradient(237.82deg, #ccc, #eee)';
    }
    const item = this.employeesData.find((e) => e.name === type);
    return item ? item.back : 'linear-gradient(237.82deg, #ccc, #eee)';
  }

  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getEmployees();
  }

  getEmployees() {
    const { Search, Type } = this.filterForm.value;
    const mappedType = this.mapType(Type);

    this.staffService.getAllStaff(this.pagingFilterModel, mappedType).subscribe({
      next: (res: any) => {
        console.log('Full API Response (Employees):', res);

        const results = Array.isArray(res?.result.data) ? res.result.data : [];
        this.employees = results.map((employee: any) => {
          switch (employee.type) {
            case 'ممرض':
              employee.type = 'ممرضين';
              break;
            case 'اداري':
              employee.type = 'إداريين';
              break;
            case 'عامل':
              employee.type = 'عمال';
              break;
            default:
              employee.type = employee.type || 'غير محدد';
          }
          return employee;
        });

        this.total = res?.result.totalCount || 0;
        this.fixed = Math.ceil(this.total / this.pageSize) || 1;

        console.log('Employees:', this.employees);
        console.log('Total Employees:', this.total);

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('فشل جلب الموظفين:', err);
        this.employees = [];
        this.total = 0;
        this.fixed = 1;
        this.cdr.detectChanges();
      },
    });
  }


  getCounts() {
    this.staffService.getCounts().subscribe({
      next: (data: any) => {
        const results = Array.isArray(data?.results) ? data.results : [];
        this.employeesData = [
          {
            name: 'أطباء',
            count: results.find((r: any) => r.type === 'Doctor')?.count || 0,
            color: 'linear-gradient(237.82deg, #0D6EFD 30.69%, #B6D4FE 105.5%)',
            back: '#0D6EFD',
          },
          {
            name: 'ممرضين',
            count: results.find((r: any) => r.type === 'Nurse')?.count || 0,
            color: 'linear-gradient(236.62deg, #20B2AA 30.14%, #A3E4E0 83.62%)',
            back: '#20B2AA',
          },
          {
            name: 'إداريين',
            count:
              results.find((r: any) => r.type === 'Administrator')?.count || 0,
            color: 'linear-gradient(237.82deg, #FFC107 30.69%, #FFE082 105.5%)',
            back: '#FFC107',
          },
          {
            name: 'عمال',
            count: results.find((r: any) => r.type === 'Worker')?.count || 0,
            color: 'linear-gradient(237.82deg, #6C757D 30.69%, #CED4DA 105.5%)',
            back: '#6C757D',
          },
        ];
      },
      error: (err) => {
        console.error('GetCounts Error:', err);
        this.employeesData = [
          { name: 'أطباء', count: 0, color: '...', back: '#0D6EFD' },
          { name: 'ممرضين', count: 0, color: '...', back: '#20B2AA' },
          { name: 'إداريين', count: 0, color: '...', back: '#FFC107' },
          { name: 'عمال', count: 0, color: '...', back: '#6C757D' },
        ];
      },
    });
  }

  getEmployeeById(id: number) {
    this.staffService.getStaffById(id).subscribe({
      next: (res) => {
        const employee = res.result;
        employee.gender =
          employee.gender === 'Male'
            ? 'ذكر'
            : employee.gender === 'Female'
              ? 'أنثى'
              : 'غير محدد';
        employee.maritalStatus =
          employee.maritalStatus === 'Single'
            ? 'أعزب'
            : employee.maritalStatus === 'Married'
              ? 'متزوج'
              : employee.maritalStatus === 'Divorced'
                ? 'مطلق'
                : employee.maritalStatus === 'Widowed'
                  ? 'أرمل'
                  : 'غير معروف';
        const insuranceAmount =
          employee.basicSalary * (employee.insurance / 100);
        const taxAmount = employee.basicSalary * (employee.tax / 100);
        employee.deductions = insuranceAmount + taxAmount;
        employee.netSalary =
          employee.basicSalary +
          (employee.allowances || 0) -
          employee.deductions;
        this.selectedEmployee = employee;
        console.log(this.selectedEmployee);
      },
      error: (err) => {
        console.error(err);
      },
    });
  }

  mapType(type: string): string | undefined {
    const typeMap: { [key: string]: string } = {
      Doctor: 'أطباء',
      Nurse: 'ممرض',
      Staff: 'اداري',
      Worker: 'عامل',
    };
    return typeMap[type] || undefined;
  }

  editEmployee() {
    if (this.selectedEmployee) {
      const modalEl = document.getElementById('employeeDetailsModal');
      if (modalEl) {
        const modalInstance = bootstrap.Modal.getInstance(modalEl);
        if (modalInstance) {
          modalInstance.hide();
          setTimeout(() => {
            this.router.navigate(['/hms/staff/edit', this.selectedEmployee.id]);
          }, 300);
        }
      }
    }
  }

  print() {
    window.print();
  }

  exportToPDF() {
    const element = this.employeeDetailsPDF.nativeElement;

    const options = {
      margin: 0.5,
      filename: `تفاصيل_الموظف_${this.selectedEmployee?.fullName || 'بدون_اسم'
        }.pdf`,
      image: { type: 'jpeg', quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'landscape' },
    };

    html2pdf().from(element).set(options).save();
  }

  inActiveEmployee() {
    this.staffService.updateInActiveStaffStatus(this.selectedEmployee.id, 'Inactive').subscribe({
      next: () => {
        this.getEmployees();
        this.messageService.add({
          severity: 'success',
          summary: 'نجاح',
          detail: 'تم تعليق الموظف بنجاح'
        });
      },
      error: (err) => {
        console.error('Error updating employee status', err);
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تعليق الموظف'
        });
      }
    });
  }
  activeEmployee() {
    this.staffService.updateActiveStaffStatus(this.selectedEmployee.id, 'Active').subscribe({
      next: () => {
        this.getEmployees();
        this.messageService.add({
          severity: 'success',
          summary: 'نجاح',
          detail: 'تم تنشيط الموظف بنجاح'
        });
      },
      error: (err) => {
        console.error('Error updating employee status', err);
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تنشيط الموظف'
        });
      }
    });
  }
  onLeaveEmployee() {
    this.staffService.updateOnLeaveStaffStatus(this.selectedEmployee.id, 'OnLeave').subscribe({
      next: () => {
        this.getEmployees();
        this.messageService.add({
          severity: 'success',
          summary: 'نجاح',
          detail: 'تم إقالة الموظف بنجاح'
        });
      },
      error: (err) => {
        console.error('Error updating employee status', err);
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء إقالة الموظف'
        });
      }
    });
  }

  suspendedEmployee() {
    this.staffService.updateSuspendedStaffStatus(this.selectedEmployee.id, 'Suspended').subscribe({
      next: () => {
        this.getEmployees();
        this.messageService.add({
          severity: 'success',
          summary: 'نجاح',
          detail: 'تم فصل الموظف بنجاح'
        });
      },
      error: (err) => {
        console.error('Error updating employee status', err);
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء فصل الموظف'
        });
      }
    });
  }

  getStatusName(status: string) {
    switch (status) {
      case 'Active':
        return 'نشط';
      case 'Inactive':
        return 'غير نشط';
      case 'Suspended':
        return 'مفصول';
      case 'OnLeave':
        return 'مستقيل';
      default:
        return 'غير معروف';
    }
  }

}
