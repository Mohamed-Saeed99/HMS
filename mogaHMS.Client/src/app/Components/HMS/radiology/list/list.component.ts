import { Component } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { MessageService } from 'primeng/api';
import { SharedService } from '../../../../Services/shared.service';
import { RadiologyService } from '../../../../Services/HMS/radiology.service';

@Component({
  selector: 'app-list',
  templateUrl: './list.component.html',
  styleUrl: './list.component.css',
})
export class ListComponent {
  TitleList = ['معمل التحاليل'];
  //
  radiologyOrders!: any;
  orderDetails!: any;
  total!: any;
  //
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  selectedService!: any;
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
    private radiologyService: RadiologyService,
    private sharedService: SharedService,
    private messageService: MessageService,
    private fb: FormBuilder
  ) {}
  ngOnInit() {
    this.getRadiologies();
  }

  getRadiologies() {
    this.radiologyService.getRadiologyOrders().subscribe({
      next: (res: any) => {
        this.radiologyOrders = res.result.data;
        console.log(this.radiologyOrders);
      },
    });
  }

  onPageChange(page: any) {
    this.pagingFilterModel.currentPage = page.page;
    this.getRadiologies();
  }

  openOrderDetails(id: number) {}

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
  //
  checkInAppointment(id: number) {
    this.radiologyService.checkIn(id).subscribe({
      next: (data) => {
        this.getRadiologies();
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
    this.radiologyService.analyse(id).subscribe({
      next: (data) => {
        this.getRadiologies();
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
    this.radiologyService.addResults(id, this.addResultsForm.value).subscribe({
      next: (data) => {
        this.getRadiologies();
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
    this.radiologyService.complete(id).subscribe({
      next: (data) => {
        this.getRadiologies();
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
    this.radiologyService.cancel(id, this.cancellationForm.value).subscribe({
      next: (data) => {
        this.getRadiologies();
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
}
