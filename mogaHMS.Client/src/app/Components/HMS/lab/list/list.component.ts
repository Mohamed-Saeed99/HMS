import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import {
  FilterModel,
  PagingFilterModel,
} from '../../../../Models/Generics/PagingFilterModel';
import { LabService } from '../../../../Services/HMS/lab.service';
import { SharedService } from '../../../../Services/shared.service';
import { MessageService } from 'primeng/api';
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
    private staffService: StaffService,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {
    this.cancellationForm = this.fb.group({
      cancellationReason: ['', Validators.required],
    });
    this.addResultsForm = this.fb.group({
      labOrderId: ['', Validators.required],
      medicalServiceDetailId: ['', Validators.required],
      performedById: ['', Validators.required],
      diagnosis: [''],
      recommendations: [''],
      isAbnormal: ['', Validators.required],
    });
  }
  ngOnInit() {
    this.getLabs();
    this.getDoctors();
  }
  getLabs() {
    this.labService.getLabOrders(this.pagingFilterModel).subscribe({
      next: (res: any) => {
        console.log("res", res)
        // this.labOrders = res.result.data;
        this.labOrders = res.result.data.map((order: any) => {
          return {
            ...order,
            createdOn: new Date(order.createdOn + 'Z'),
            appointmentDate: order.appointmentDate ? new Date(order.appointmentDate + 'Z') : null
          };
        });

        this.total = res.result.totalCount;

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('فشل جلب طلبات المعمل:', err);
      }
    });
  }

  getDoctors() {
    this.staffService.getDoctors('', 1, 1000).subscribe({
      next: (res: any) => {
        this.doctors = res.result.data.filter(
          (doc) => doc.departmentName === 'قسم التحاليل'
        );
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

  addResults(orderId: number) {
    if (this.addResultsForm.invalid) return;

    const formData = new FormData();

    formData.append('labOrderId', orderId.toString());
    formData.append(
      'medicalServiceDetailId',
      this.addResultsForm.value.medicalServiceDetailId
    );
    formData.append('diagnosis', this.addResultsForm.value.diagnosis);
    formData.append(
      'recommendations',
      this.addResultsForm.value.recommendations
    );
    formData.append('performedById', this.addResultsForm.value.performedById);
    formData.append(
      'isAbnormal',
      this.addResultsForm.value.isAbnormal.toString()
    );

    this.selectedFiles.forEach((file) => {
      formData.append('files', file, file.name);
    });

    this.labService.addResults(orderId, formData).subscribe({
      next: () => {
        this.getLabs();
        console.log(formData);
        this.messageService.add({
          severity: 'success',
          summary: 'تم الحفظ',
          detail: 'تم حفظ نتيجة التحليل بنجاح',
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
      performedById: '',
      referenceRange: '',
      isAbnormal: null,
    });

    // const modal = new bootstrap.Modal(
    //   document.getElementById('addResultModal')!
    // );
    // modal.show();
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
  getPaymentMethodArabic(method: number | string | null): string {
    switch (method) {
      case 1:
      case 'Cash':
        return 'نقدي';
      case 2:
      case 'Visa':
        return 'بطاقة';
      case 3:
      case 'Insurance':
        return 'تأمين';
      case 4:
      case 'Corporate':
        return 'شركات';
      default:
        return '—';
    }
  }

  getStatusColor(status: string): string {
    switch (status) {
      case 'قيد الانتظار':
        return '#FFA500';
      case 'داخل المعمل':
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
    this.getLabs();
  }
}
