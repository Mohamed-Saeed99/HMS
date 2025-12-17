import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { LabService } from '../../../../Services/HMS/lab.service';
import { SharedService } from '../../../../Services/shared.service';
import { MessageService } from 'primeng/api';
declare var bootstrap: any;
@Component({
  selector: 'app-list',
  templateUrl: './list.component.html',
  styleUrl: './list.component.css',
})
export class ListComponent {
  TitleList = ['معمل التحاليل'];
  //
  labOrders!: any;
  orderDetails!: any;
  total!: any;
  //
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };

  isFilter = true;
  //
  userName = sessionStorage.getItem('fullName');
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
  assignDoctorForm!: FormGroup;
  cancellationForm!: FormGroup;
  addResultsForm!: FormGroup;
  //
  doctors!: any[];

  constructor(
    private labService: LabService,
    private sharedService: SharedService,
    private messageService: MessageService,
    private fb: FormBuilder
  ) {
    this.cancellationForm = this.fb.group({
      cancellationReason: ['', Validators.required],
    });
    this.addResultsForm = this.fb.group({
      labOrderId: ['', Validators.required],
      medicalServiceDetailId: ['', Validators.required],
      resultValue: ['', Validators.required],
      unit: ['', Validators.required],
      referenceRange: ['', Validators.required],
      isAbnormal: ['', Validators.required],
    });
  }
  ngOnInit() {
    this.getLabs();
  }
  getLabs() {
    this.labService.getLabOrders().subscribe({
      next: (res: any) => {
        this.labOrders = res.result.data;
        console.log(this.labOrders);
      },
    });
  }
  openOrderDetails(id: number) {
    this.labService.getLabOrderById(id).subscribe({
      next: (res: any) => {
        this.orderDetails = res.result;
        const modalElement = document.getElementById('bookingDetailsModal');
        if (modalElement) {
          const modal = new bootstrap.Modal(modalElement);
          modal.show();
        }
      },
    });
  }
  onPageChange(page: any) {
    this.pagingFilterModel.currentPage = page.page;
    this.getLabs();
  }
  //
  checkInAppointment(id: number) {
    this.labService.checkIn(id).subscribe({
      next: (data) => {
        this.getLabs();
        this.openOrderDetails(id);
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
  analyseAppointment(id: number) {
    this.labService.analyse(id).subscribe({
      next: (data) => {
        this.getLabs();
        this.openOrderDetails(id);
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
  addResults(id: number) {
    this.labService.addResults(id, this.addResultsForm.value).subscribe({
      next: (data) => {
        this.getLabs();
        this.openOrderDetails(id);
        this.messageService.add({
          severity: 'success',
          summary: 'تم التحديث',
          detail: 'تم التحديث بنجاح',
        });
        this.sharedService.closeModal('deleteAppointmentModal');
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل',
          detail: 'حدث خطأ أثناء التحديث',
        });
      },
    });
  }
  completeAppointment(id: number) {
    this.labService.complete(id).subscribe({
      next: (data) => {
        this.getLabs();
        this.openOrderDetails(id);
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
    this.labService.cancel(id, this.cancellationForm.value).subscribe({
      next: (data) => {
        this.getLabs();
        this.openOrderDetails(id);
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
  selectedService: any;

  openAddResultModal(service: any) {
    this.selectedService = service;

    this.addResultsForm.patchValue({
      labOrderId: this.orderDetails.id,
      medicalServiceDetailId: service.medicalServiceDetailId,
      resultValue: '',
      unit: '',
      referenceRange: '',
      isAbnormal: null,
    });

    // const modal = new bootstrap.Modal(
    //   document.getElementById('addResultModal')!
    // );
    // modal.show();
  }
}
