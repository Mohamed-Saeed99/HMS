import {
  trigger,
  transition,
  style,
  animate,
  query,
} from '@angular/animations';
import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { StaffService } from '../../../../Services/HMS/staff.service';
import {
  FilterModel,
  PagingFilterModel,
} from '../../../../Models/Generics/PagingFilterModel';
import { PagedResponseModel } from '../../../../Models/Generics/PagedResponseModel';
import { SharedService } from '../../../../Services/shared.service';
declare var bootstrap: any;

import html2pdf from 'html2pdf.js';
import Swal from 'sweetalert2';
import { MessageService } from 'primeng/api';
@Component({
  selector: 'app-doctors-list',
  templateUrl: './doctors-list.component.html',
  styleUrl: './doctors-list.component.css',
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
export class DoctorsListComponent implements OnInit {
  @ViewChild('printSection', { static: false }) printSection!: ElementRef;

  TitleList = ['إدارة الأطباء', 'الأطباء'];
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  pagedResponseModel: PagedResponseModel<any> = {};
  doctorsData!: any[];
  //
  doctors: any[] = [];
  filterForm!: FormGroup;
  summaryForm!: FormGroup;
  //
  pageSize = 1;
  currentPage = 1;
  total = 0;
  fixed = Math.ceil(this.total / this.pageSize);
  summary: any = null;
  loading = false;

  //
  selectedDoctor!: any;
  isFilter = true;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private doctorService: StaffService,
    private router: Router,
    private sharedService: SharedService,
    private messageService: MessageService
  ) {
    this.filterForm = this.fb.group({
      Search: [null],
      Status: [''],
    });
    this.summaryForm = this.fb.group({
      fromDate: [null, Validators.required],
      toDate: [null, Validators.required],
    });
  }
  ngOnInit(): void {
    this.getDoctors();
    // this.getCounts();
    this.userRole = sessionStorage.getItem('role');
  }
  getDoctors() {
    this.doctorService
      .getDoctors(
        this.pagingFilterModel.searchText,
        this.pagingFilterModel.currentPage,
        this.pagingFilterModel.pageSize
      )
      .subscribe({
        next: (res: any) => {
          console.log('doc', res);
          this.doctors = res.result.data;

          this.total = res.result.totalCount;
        },
        error: () => { },
      });
  }
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getDoctors();
  }

  filterChecked(filters: FilterModel[]) {
    this.pagingFilterModel.filterList = filters;
    this.pagingFilterModel.currentPage = 1;
    this.getDoctors();
  }

  ApplyCardFilter(item: any) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = this.sharedService.CreateFilterList(
      'Type',
      item.value
    );
    this.getDoctors();
  }
  //
  openDoctorModal(id: number) {
    this.getDoctorById(id);
    const modal = new bootstrap.Modal(
      document.getElementById('doctorDetailsModal')!
    );
    modal.show();
  }
  getDoctorById(id: number) {
    this.doctorService.getDoctorById(id).subscribe((res) => {
      console.log('res', res);
      this.selectedDoctor = {
        ...res.result,
        gender: this.translateGender(res.result.gender),
        maritalStatus: this.translateMaritalStatus(res.result.maritalStatus),
        degree: this.translateDegree(res.result.degree),
        doctorSchedules: res.result.doctorSchedules?.map((schedule: any) => ({
          ...schedule,
          weekDay: this.translateWeekDay(schedule.weekDay),
        })),
      };
      console.log(this.selectedDoctor);
    });
  }
  //
  getCounts() {
    this.doctorService.getDoctorsCount().subscribe({
      next: (data: any) => {
        this.doctorsData = data.results;
      },
      error: (err) => { },
    });
  }
  getDoctorColor(type: string): string {
    const item = this.doctorsData.find((e) => e.name === type);
    return item ? item.back : 'linear-gradient(237.82deg, #ccc, #eee)';
  }
  //
  editDoctor(doctorId: number): void {
    const modalElement = document.getElementById('doctorDetailsModal');
    if (modalElement) {
      const modal = bootstrap.Modal.getInstance(modalElement);
      if (modal) {
        modal.hide();
      }
    }

    this.router.navigate(['/hms/settings/doctors', doctorId]);
  }
  print() { }
  exportToPDF() {
    if (!this.printSection) return;

    const doctorName = this.selectedDoctor?.fullName || '---';

    const options = {
      margin: 0.5,
      filename: `تفاصيل الدكتور - ${doctorName}.pdf`,
      image: { type: 'jpeg', quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'landscape' },
    };

    const element = this.printSection.nativeElement;

    html2pdf().from(element).set(options).save();
  }
  susbendDoctor() { }

  goToEditDoctor(id: any, event: Event) {
    event.stopPropagation();
    this.router.navigate(['/hms/settings/doctors'], {
      queryParams: { id: id },
    });
  }
  // =======================================================================================

  private translateWeekDay(weekDay: string): string {
    const weekDayMap: { [key: string]: string } = {
      Sunday: 'الأحد',
      Monday: 'الإثنين',
      Tuesday: 'الثلاثاء',
      Wednesday: 'الأربعاء',
      Thursday: 'الخميس',
      Friday: 'الجمعة',
      Saturday: 'السبت',
    };
    return weekDayMap[weekDay] || weekDay;
  }

  private translateGender(gender: string): string {
    const genderMap: { [key: string]: string } = {
      Male: 'ذكر',
      Female: 'أنثى',
    };
    return genderMap[gender] || gender;
  }

  private translateMaritalStatus(status: string): string {
    const maritalStatusMap: { [key: string]: string } = {
      Single: 'أعزب',
      Married: 'متزوج',
      Divorced: 'مطلق',
      Widowed: 'أرمل',
    };
    return maritalStatusMap[status] || status;
  }

  private translateDegree(degree: string): string {
    const degreeMap: { [key: string]: string } = {
      PhD: 'دكتوراه',
      Master: 'ماجستير',
      Bachelor: 'بكالوريوس',
      Diploma: 'دبلوم',
    };
    return degreeMap[degree] || degree;
  }
  getGeneralServiceName(medicalServices: any[]): string {
    const generalService = medicalServices.find(
      (service) => service.type === 'General'
    );
    if (generalService) {
      return generalService.name.replace('كشف', '').trim();
    }
    return '---';
  }
  //
  formatTime(time: string): string {
    const [hours, minutes, seconds] = time.split(':').map(Number);
    const date = new Date();
    date.setHours(hours, minutes, seconds);
    return new Intl.DateTimeFormat('en-US', {
      hour: 'numeric',
      minute: '2-digit',
      second: '2-digit',
      hour12: true,
    }).format(date);
  }
  deleteDoctor(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل تريد حذف هذا الطبيب؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.doctorService.deleteDoctor(id).subscribe({
          next: (res: any) => {
            this.getDoctors();
            if (res.isSuccess == true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم الحذف بنجاح',
                detail: 'تم حذف الطبيب بنجاح',
              });
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل الحذف',
                detail: 'فشل حذف الطبيب',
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
  loadSummary() {
    if (this.summaryForm.invalid) return;

    this.loading = true;
    this.summary = null;

    const from = this.summaryForm.value.fromDate;
    const to = this.summaryForm.value.toDate;

    this.doctorService
      .getFinancialSummaryForDoctor(this.selectedDoctor.id, from, to)
      .subscribe({
        next: (res) => {
          if (res.isSuccess) {
            this.summary = res.result;
          }
          this.loading = false;
        },
        error: () => {
          this.loading = false;
        },
      });
  }
}
