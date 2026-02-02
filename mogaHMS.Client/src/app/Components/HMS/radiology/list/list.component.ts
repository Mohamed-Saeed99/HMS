import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import {
  FilterModel,
  PagingFilterModel,
} from '../../../../Models/Generics/PagingFilterModel';
import { MessageService } from 'primeng/api';
import { SharedService } from '../../../../Services/shared.service';
import { RadiologyService } from '../../../../Services/HMS/radiology.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
declare var bootstrap: any;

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
    private staffService: StaffService,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {
    this.cancellationForm = this.fb.group({
      cancellationReason: ['', Validators.required],
    });
    this.addResultsForm = this.fb.group({
      radiologyOrderId: ['', Validators.required],
      medicalServiceDetailId: ['', Validators.required],
      diagnosis: [''],
      performedById: ['', Validators.required],
      recommendations: [''],
      isAbnormal: ['', Validators.required],
    });
  }
  ngOnInit() {
    this.getRadiologies();
    this.getDoctors();
  }

  getRadiologies() {
    this.radiologyService.getRadiologyOrders(this.pagingFilterModel).subscribe({
      next: (res: any) => {
        console.log('Full API Response (Radiologies):', res);

        // this.radiologyOrders = res.result.data;
        this.radiologyOrders = res.result.data.map((order: any) => {
          return {
            ...order,
            createdOn: new Date(order.createdOn + 'Z')
          };
        });

        this.total = res.result.totalCount;

        console.log('Radiology Orders:', this.radiologyOrders);
        console.log('Total Radiology Orders:', this.total);

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('فشل جلب طلبات الأشعة:', err);
      }
    });
  }

  getDoctors() {
    this.staffService.getDoctors('', 1, 1000).subscribe({
      next: (res: any) => {
        this.doctors = res.result.data.filter(
          (doc) => doc.departmentName === 'قسم الأشعة'
        );
      },
    });
  }

  onPageChange(page: any) {
    this.pagingFilterModel.currentPage = page.page;
    this.getRadiologies();
  }

  openOrderDetails(id: number) {
    this.radiologyService.getRadiologyOrderById(id).subscribe({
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

  openAddResultModal(service: any) {
    this.selectedService = service;

    this.addResultsForm.patchValue({
      radiologyOrderId: this.orderDetails.id,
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
  addResults(orderId: number) {
    if (this.addResultsForm.invalid) return;

    const formData = new FormData();

    formData.append('radiologyOrderId', orderId.toString());
    formData.append(
      'medicalServiceDetailId',
      this.addResultsForm.value.medicalServiceDetailId
    );
    formData.append('diagnosis', this.addResultsForm.value.diagnosis);
    formData.append(
      'recommendations',
      this.addResultsForm.value.recommendations
    );
    formData.append(
      'isAbnormal',
      this.addResultsForm.value.isAbnormal.toString()
    );
    formData.append('performedById', this.addResultsForm.value.performedById);

    this.selectedFiles.forEach((file) => {
      formData.append('files', file, file.name);
    });

    this.radiologyService.addResults(orderId, formData).subscribe({
      next: () => {
        this.getRadiologies();

        console.log(formData);
        this.messageService.add({
          severity: 'success',
          summary: 'تم الحفظ',
          detail: 'تم حفظ نتيجة الأشعة بنجاح',
        });

        this.selectedFiles = [];
        this.addResultsForm.reset();
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل',
          detail: 'حدث خطأ أثناء حفظ النتيجة',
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
  //
  selectedFiles: File[] = [];

  onFilesSelected(event: any) {
    const files: FileList = event.target.files;
    this.selectedFiles = [];

    for (let i = 0; i < files.length; i++) {
      this.selectedFiles.push(files.item(i)!);
    }
  }

  getFileIcon(type: string): string {
    if (type.includes('pdf')) return 'fa-file-pdf';
    if (type.includes('image')) return 'fa-image';
    if (type.includes('excel') || type.includes('spreadsheet'))
      return 'fa-file-excel';
    return 'fa-file';
  }
  getStatusColor(status: string): string {
    switch (status) {
      case 'قيد الانتظار':
        return '#FFA500';
      case 'داخل قسم الأشعة':
        return '#3A86FF';
      case 'ملغي':
        return '#EF233C';
      case 'مكتمل':
        return '#2ECC71';
      default:
        return '#999999';
    }
  }
  filterChecked(filters: FilterModel[]) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = filters;
    if (filters.some((i) => i.categoryName == 'SearchText'))
      this.pagingFilterModel.searchText = filters.find(
        (i) => i.categoryName == 'SearchText'
      )?.itemValue;
    else this.pagingFilterModel.searchText = '';
    this.getRadiologies();
  }
}
