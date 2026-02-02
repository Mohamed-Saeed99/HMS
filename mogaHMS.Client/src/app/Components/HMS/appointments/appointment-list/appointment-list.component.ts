import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { trigger, transition, style, animate } from '@angular/animations';
import { MessageService } from 'primeng/api';
import { AppointmentService } from '../../../../Services/HMS/appointment.service';
import { Patients } from '../../../../Models/HMS/patient';
import {
  FilterModel,
  PagingFilterModel,
} from '../../../../Models/Generics/PagingFilterModel';
import { PagedResponseModel } from '../../../../Models/Generics/PagedResponseModel';
import { SharedService } from '../../../../Services/shared.service';
declare var html2pdf: any;
declare var bootstrap: any;
import Swal from 'sweetalert2';
import { Modal } from 'bootstrap';
import { FormDropdownModel } from '../../../../Models/Generics/FormDropdownModel';

@Component({
  selector: 'app-appointment-list',
  templateUrl: './appointment-list.component.html',
  styleUrl: './appointment-list.component.css',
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
export class AppointmentListComponent implements OnInit {
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  isFilter = true;
  patients: Patients[] = [];
  patientServices: any[] = [];
  filterForm!: FormGroup;
  totalPrice = 0;
  total = 0;
  //
  selectedAppointment: any;
  userName = sessionStorage.getItem('fullName');
  appStatus!: any;

  //
  medicalServices: any[];
  totalAmountForShift: any;
  closedBy: any;
  closedAt: any;
  shiftDay = new Date().toLocaleDateString('ar-EG', { weekday: 'long' });
  shifts!: any;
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
    private appointmentService: AppointmentService,
    private fb: FormBuilder,
    private messageService: MessageService,
    private sharedService: SharedService,
    private cdr: ChangeDetectorRef,
  ) {}
  ngOnInit() {
    this.filterForm = this.fb.group({
      Type: [''],
      Search: [''],
    });
    this.getPatients();
    this.getCounts();
    this.getAllShifts();
  }

  exportToPDF() {
    const pdfDiv = document.getElementById('printablePDFContent');

    if (!pdfDiv) return;

    const opt = {
      margin: 0.5,
      filename: 'تفاصيل حجز رقم ' + this.selectedAppointment.id + '.pdf',
      image: { type: 'jpeg', quality: 1 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' },
    };

    const clonedDiv = pdfDiv.cloneNode(true) as HTMLElement;
    clonedDiv.style.display = 'block';
    document.body.appendChild(clonedDiv);

    html2pdf()
      .set(opt)
      .from(clonedDiv)
      .save()
      .then(() => {
        document.body.removeChild(clonedDiv);
      });
  }

  getPatients() {
    this.appointmentService
      .getAllAppointments(
        this.pagingFilterModel.searchText,
        this.pagingFilterModel.currentPage,
        this.pagingFilterModel.pageSize,
      )
      .subscribe({
        next: (res) => {
          console.log(res);
          this.patients = (res as any).result.data;
          this.total = (res as any).result.totalCount;

          console.log('Patients : ', this.patients);
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.messageService.add({
            severity: 'error',
            summary: 'فشل',
            detail: 'حدث خطأ أثناء جلب البيانات',
          });
        },
      });
  }

  filterChecked(filters: FilterModel[]) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = filters;
    if (filters.some((i) => i.categoryName == 'SearchText'))
      this.pagingFilterModel.searchText = filters.find(
        (i) => i.categoryName == 'SearchText',
      )?.itemValue;
    else this.pagingFilterModel.searchText = '';
    this.getPatients();
  }

  resetFilters() {
    this.filterForm.reset();
    this.filterForm.patchValue({ Type: '' });
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = [];
    this.pagingFilterModel.searchText = '';
    this.getPatients();
    this.getCounts();
  }

  onPageChange(page: any) {
    this.pagingFilterModel.currentPage = page.page;
    this.getPatients();
  }
  openAppointmentModal(id: number) {
    this.appointmentService.getAppointmentById(id).subscribe({
      next: (data) => {
        console.log('res1', data);
        this.selectedAppointment = data.result;
        console.log('res2', this.selectedAppointment);
      },
      error: (err) => {
        console.error('Failed to fetch appointment', err);
        this.messageService.add({
          severity: 'error',
          summary: 'فشل',
          detail: 'حدث خطأ أثناء جلب البيانات',
        });
      },
    });
  }
  getCounts() {
    this.appointmentService.getCounts().subscribe({
      next: (res) => {
        if (!res.isSuccess || !res.result) return;

        const summary = res.result;

        this.appStatus = [
          {
            name: 'إجمالي الكشوفات',
            count: summary.totalGeneral,
            color: 'linear-gradient(237.82deg, #3A86FF 30.69%, #87BFFF 105.5%)',
            back: '#3A86FF',
          },
          {
            name: 'قيد الانتظار',
            count: summary.pending,
            color: 'linear-gradient(236.62deg, #FB8500 30.14%, #FFD199 83.62%)',
            back: '#FB8500',
          },
          {
            name: 'داخل العيادة',
            count: summary.checkedIn,
            color: 'linear-gradient(236.62deg, #8338EC 30.14%, #CDB4DB 83.62%)',
            back: '#8338EC',
          },
          {
            name: 'مكتملة',
            count: summary.completed,
            color: 'linear-gradient(236.62deg, #06D6A0 30.14%, #C4F8E2 83.62%)',
            back: '#06D6A0',
          },
          {
            name: 'ملغية',
            count: summary.cancelled,
            color: 'linear-gradient(236.62deg, #EF233C 30.14%, #F8B4B4 83.62%)',
            back: '#EF233C',
          },
        ];
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل التحميل',
          detail: 'حدث خطأ أثناء تحميل ملخص الحجوزات',
        });
      },
    });
  }

  //
  checkInAppointment(id: number) {
    this.appointmentService.checkInAppointment(id).subscribe({
      next: (data) => {
        this.getPatients();
        this.getCounts();
        this.openAppointmentModal(id);
        this.messageService.add({
          severity: 'success',
          summary: 'تم تغيير الحالة',
          detail: 'تم تغيير الحالة بنجاح',
        });
        this.sharedService.closeModal('deleteAppointmentModal');
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل',
          detail: 'حدث خطأ أثناء تغيير الحالة',
        });
      },
    });
  }
  completeAppointment(id: number) {
    this.appointmentService.cmpleteAppointment(id).subscribe({
      next: (data) => {
        this.getPatients();
        this.getCounts();
        this.openAppointmentModal(id);
        this.messageService.add({
          severity: 'success',
          summary: 'تم تغيير الحالة',
          detail: 'تم تغيير الحالة بنجاح',
        });
        this.sharedService.closeModal('deleteAppointmentModal');
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل',
          detail: 'حدث خطأ أثناء تغيير الحالة',
        });
      },
    });
  }
  deleteAppointment(id: number) {
    this.appointmentService.deleteAppointment(id).subscribe({
      next: (data) => {
        this.getPatients();
        this.getCounts();
        this.openAppointmentModal(id);
        this.messageService.add({
          severity: 'success',
          summary: 'تم الإلغاء',
          detail: 'تم الإلغاء بنجاح',
        });
        this.sharedService.closeModal('deleteAppointmentModal');
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل',
          detail: 'حدث خطأ أثناء الإلغاء',
        });
      },
    });
  }
  //

  closeShift() {
    Swal.fire({
      title: 'هل أنت متأكد أنك تريد إغلاق الشيفت؟',
      text: 'لن يمكنك إضافة حجوزات أخرى',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'نعم، أغلق الشيفت',
      cancelButtonText: 'لا، إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.appointmentService.closeShift().subscribe({
          next: () => {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإغلاق',
              detail: 'تم إغلاق الشيفت بنجاح',
            });
          },
          error: () => {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل',
              detail: 'حدث خطأ أثناء إغلاق الشيفت',
            });
          },
        });
      } else if (result.dismiss === Swal.DismissReason.cancel) {
        const modalElement = document.getElementById('cashMovementModal');
        if (modalElement) {
          const modal = new Modal(modalElement);
          modal.show();
        }
      }
    });
  }
  getAllShifts() {
    this.appointmentService.getAllShifts().subscribe({
      next: (data: any) => {
        this.shifts = data.result;
        console.log('Shifts : ', this.shifts);
      },
    });
  }
  confirmShiftClose() {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل تريد إغلاق حركة الشيفت؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'نعم، أغلق الشيفت',
      cancelButtonText: 'إلغاء',
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
    }).then((result) => {
      if (result.isConfirmed) {
        this.appointmentService.closeShift().subscribe(
          (res) => {
            console.log(res);

            if (res?.isSuccess) {
              const data = res.results;
              this.medicalServices = data.medicalServices;
              this.totalAmountForShift = data.totalAmount;
              this.closedBy = data.closedBy;
              this.closedAt = data.closedAt;

              const modalElement = document.getElementById('shiftReportModal');
              const modal = new bootstrap.Modal(modalElement);
              modal.show();
            } else {
              Swal.fire('خطأ', res.message || 'حدث خطأ ما', 'error');
            }
          },
          () => {
            Swal.fire('خطأ', 'فشل الاتصال بالسيرفر', 'error');
          },
        );
      }
    });
  }
  printShiftReport() {
    const element = document.getElementById('printableShiftModal');
    const opt = {
      margin: 0.5,
      filename: `تقرير-إيرادات-الشيفت-${new Date().toLocaleDateString(
        'ar-EG',
      )}.pdf`,
      image: { type: 'jpeg', quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'cm', format: 'a4', orientation: 'landscape' },
    };
    html2pdf().set(opt).from(element).save();
  }
  //
  backToMainModal(
    currentModalId: string,
    mainModalId: string = 'bookingDetailsModal',
  ) {
    const currentModalEl = document.getElementById(currentModalId);
    const mainModalEl = document.getElementById(mainModalId);

    const currentModal = bootstrap.Modal.getInstance(currentModalEl!);
    const mainModal = new bootstrap.Modal(mainModalEl!);

    if (currentModal) {
      currentModal.hide();
      setTimeout(() => {
        document
          .querySelectorAll('.modal-backdrop')
          .forEach((el) => el.remove());
        document.body.classList.add('modal-open');
        mainModal.show();
      }, 100);
    }
  }
  //
  selectedShiftId: number | null = null;
  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return `${this.getDayName(dateString)} ${date.toLocaleDateString(
      'ar-EG',
    )} - ${date.toLocaleTimeString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
    })}`;
  }

  formatDateOnly(dateString: string): string {
    return new Date(dateString).toLocaleDateString('ar-EG');
  }

  formatTime(dateString: string): string {
    return new Date(dateString).toLocaleTimeString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
    });
  }

  formatShiftLabel(shift: any): string {
    if (!shift.closedAt) {
      return `🟢 شيفت مفتوح | بدأ: ${this.formatDate(shift.openedAt)}`;
    }

    return `🔒 شيفت مقفول | ${this.getDayName(
      shift.closedAt,
    )} ${this.formatDateOnly(shift.closedAt)}
من ${this.formatTime(shift.openedAt)} → ${this.formatTime(
      shift.closedAt,
    )} | الإجمالي: ${shift.totalAmount} ج | بواسطة: ${shift.closedBy || '—'}`;
  }

  openChooseShiftModal() {
    this.getAllShifts();
    const modalElement = document.getElementById('chooseShiftModal');
    const modal = new bootstrap.Modal(modalElement!);
    modal.show();
  }

  openShiftReport() {
    if (!this.selectedShiftId) {
      Swal.fire('تنبيه', 'من فضلك اختر شيفت أولاً', 'warning');
      return;
    }

    this.appointmentService.getShiftById(this.selectedShiftId).subscribe({
      next: (res: any) => {
        if (res?.isSuccess) {
          const data = res.result;
          this.medicalServices = data.medicalServices;
          this.totalAmountForShift = data.totalAmount;
          this.closedBy = data.closedBy;
          this.closedAt = data.closedAt;
          this.shiftDay = data.day;
          this.userName = data.closedBy;
          const chooseModal = bootstrap.Modal.getInstance(
            document.getElementById('chooseShiftModal')!,
          );
          chooseModal?.hide();
          const reportModal = new bootstrap.Modal(
            document.getElementById('shiftReportModal')!,
          );
          reportModal.show();
        } else {
          Swal.fire('خطأ', res.message || 'حدث خطأ ما', 'error');
        }
      },
      error: () => {
        Swal.fire('خطأ', 'فشل الاتصال بالسيرفر', 'error');
      },
    });
  }
  getDayName(dateString: string): string {
    const date = new Date(dateString);
    const days = [
      'الأحد',
      'الإثنين',
      'الثلاثاء',
      'الأربعاء',
      'الخميس',
      'الجمعة',
      'السبت',
    ];
    return days[date.getDay()];
  }
  getStatusColor(status: string): string {
    switch (status) {
      case 'قيد الانتظار':
        return '#FFA500';
      case 'داخل العيادة':
        return '#3A86FF';
      case 'ملغي':
        return '#EF233C';
      case 'مكتمل':
        return '#2ECC71';
      default:
        return '#999999';
    }
  }
}
