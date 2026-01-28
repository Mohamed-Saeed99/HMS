import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import {
  PagingFilterModel,
  FilterModel,
} from '../../../../Models/Generics/PagingFilterModel';
import { AdmissionService } from '../../../../Services/HMS/admission.service';
import { AppointmentService } from '../../../../Services/HMS/appointment.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
declare var bootstrap: any;
declare var html2pdf: any;

@Component({
  selector: 'app-list',
  templateUrl: './list.component.html',
  styleUrl: './list.component.css',
})
export class ListComponent {
  admissions: any[] = [];
  admissionSummaryCards!: any;
  totalRecords = 0;
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };

  loading = false;
  isFilter = true;
  wards: any[] = [];
  doctors: any[] = [];
  counts: any = {};
  patientDetails: any = null;
  medicalHistory: any = null;

  // admissionForm!: FormGroup;
  assignDoctorForm!: FormGroup;
  addServiceToAddmisssionForm!: FormGroup;
  updateStatusForm!: FormGroup;
  dischargeForm!: FormGroup;
  total: number;
  selectedAdmissionId!: number;

  constructor(
    private admissionService: AdmissionService,
    private appointmentService: AppointmentService,
    private fb: FormBuilder,
    private doctorService: StaffService,
    private messageService: MessageService,
  ) {
    this.assignDoctorForm = this.fb.group({
      doctorId: ['', Validators.required],
    });

    this.addServiceToAddmisssionForm = this.fb.group({
      medicalServiceId: ['', Validators.required],
      doctorId: [null],
    });

    this.updateStatusForm = this.fb.group({
      status: ['', Validators.required],
      notes: [''],
    });

    this.dischargeForm = this.fb.group({
      dischargeSummary: [''],
    });
  }

  ngOnInit(): void {
    this.loadAdmissions();
    this.getAdmissionSummary();
    this.loadWards();
    this.getDoctors();
    this.geteMdicalServices();
  }

  loadAdmissions(): void {
    this.loading = true;
    this.admissionService
      .getAdmissions(
        this.pagingFilterModel.searchText,
        this.pagingFilterModel.currentPage,
        this.pagingFilterModel.pageSize,
      )
      .subscribe({
        next: (res: any) => {
          this.admissions = res.result.data;
          console.log('res', this.admissions);

          this.totalRecords = res.result.totalCount;
          this.loading = false;
        },
        error: () => (this.loading = false),
      });
  }
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.loadAdmissions();
  }

  getAdmissionSummary() {
    this.admissionService.getSummary().subscribe({
      next: (res) => {
        if (!res.isSuccess || !res.result) return;

        const s = res.result;

        this.admissionSummaryCards = [
          {
            name: 'المرضى المحجوزين',
            count: s.currentInpatients,
            color: 'linear-gradient(237.82deg, #3A86FF 30.69%, #87BFFF 105.5%)',
          },
          {
            name: 'إشغال الأسرة',
            count: `${s.bedOccupancyRate}%`,
            subText: `${s.bedOccupancyCount} سرير مشغول`,
            color: 'linear-gradient(236.62deg, #8338EC 30.14%, #CDB4DB 83.62%)',
          },
          {
            name: 'دخول اليوم',
            count: s.admissionsToday,
            color: 'linear-gradient(236.62deg, #06D6A0 30.14%, #C4F8E2 83.62%)',
          },
          {
            name: 'خروج اليوم',
            count: s.dischargesToday,
            color: 'linear-gradient(236.62deg, #EF233C 30.14%, #F8B4B4 83.62%)',
          },
          {
            name: 'حالات حرجة',
            count: s.criticalCases,
            color: 'linear-gradient(236.62deg, #FB8500 30.14%, #FFD199 83.62%)',
          },
          {
            name: 'متوسط الإقامة',
            count: `${s.avgLengthOfStay}`,
            subText: 'يوم',
            color: 'linear-gradient(243.59deg, #FFBE0B 33.41%, #FFE8A3 96.19%)',
          },
        ];
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل التحميل',
          detail: 'حدث خطأ أثناء تحميل ملخص التنويم',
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
    this.loadAdmissions();
  }

  loadWards(): void {
    this.admissionService.getWards().subscribe((res) => {
      this.wards = res.result.data;
      console.log('res', this.wards);
    });
  }

  getMedicalHistory(patientId: number): void {
    this.admissionService
      .getMedicalHistory(patientId)
      .subscribe((res) => console.log(res));
  }
  getDoctors() {
    this.doctorService.getDoctors('', 1, 10000).subscribe({
      next: (res: any) => {
        this.doctors = res.result.data;
        console.log('doc', this.doctors);
        this.total = res.totalCount;
      },
      error: () => {},
    });
  }
  medicalServices!: any;
  geteMdicalServices() {
    this.appointmentService.getServices(1, 10000).subscribe({
      next: (res) => {
        this.medicalServices = res.result.data;
        console.log(this.medicalServices);
      },
      error: () => {},
    });
  }
  openPatientDetails(admission: any) {
    this.admissionService.getAdmissionById(admission.id).subscribe((res) => {
      const details = res.result;

      details.admissionDate = details.admissionDate
        ? new Date(details.admissionDate + 'Z')
        : null;

      details.dischargeDate = details.dischargeDate
        ? new Date(details.dischargeDate + 'Z')
        : null;

      this.patientDetails = details;

      console.log(this.patientDetails);
      this.selectedAdmissionId = this.patientDetails.id;

      const modal = new bootstrap.Modal(
        document.getElementById('inpatientDetailsModal') as HTMLElement,
      );
      modal.show();
    });
  }

  // edit
  // editAdmission(data: any) {
  //   this.selectedAdmissionId = data.id;
  //   this.admissionForm.patchValue({
  //     patientName: data.patientName,
  //     patientPhone: data.patientPhone,
  //     patientGender: data.patientGender,
  //     patientBirthDate: data.patientBirthDate,
  //     patientNationalId: data.patientNationalId,
  //     patientAddress: data.patientAddress,
  //     departmentId: data.departmentId,
  //     doctorId: data.doctorId,
  //     roomId: data.roomId,
  //     bedId: data.bedId,
  //     admissionType: data.admissionType,
  //     paymentMethod: data.paymentMethod,
  //     companionName: data.companionName,
  //     companionNationalId: data.companionNationalId,
  //     companionPhone: data.companionPhone,
  //     notes: data.notes,
  //   });
  //   const modalElement = document.getElementById('editAdmissionModal');
  //   const modal = new bootstrap.Modal(modalElement);
  //   modal.show();
  // }
  mapStatusToArabic(status: string): string {
    switch (status) {
      case 'Admitted':
        return 'محجوز';
      case 'UnderTreatment':
        return 'تحت العلاج';
      case 'InSurgery':
        return 'داخل غرفة العمليات';
      case 'InICU':
        return 'في العناية المركزة';
      case 'Transferred':
        return 'تم النقل';
      case 'Discharged':
        return 'تم الخروج';
      case 'LAMA':
        return 'خرج ضد النصيحة الطبية';
      case 'Deceased':
        return 'متوفّى';
      default:
        return 'غير معروف';
    }
  }

  getStatusColor(status: string): string {
    switch (status) {
      case 'Admitted':
        return '#3A86FF';
      case 'UnderTreatment':
        return '#4CC9F0';
      case 'InSurgery':
        return '#FF9F1C';
      case 'InICU':
        return '#EF233C';
      case 'Transferred':
        return '#6C757D';
      case 'Discharged':
        return '#2ECC71';
      case 'LAMA':
        return '#FFC107';
      case 'Deceased':
        return '#212529';
      default:
        return '#ADB5BD';
    }
  }

  admissionStatusMap: Record<string, { label: string; class: string }> = {
    Admitted: {
      label: 'محجوز',
      class: 'text-primary',
    },
    UnderTreatment: {
      label: 'تحت العلاج',
      class: 'text-info',
    },
    InSurgery: {
      label: 'داخل العمليات',
      class: 'text-warning',
    },
    InICU: {
      label: 'العناية المركزة',
      class: 'text-danger',
    },
    Transferred: {
      label: 'تم النقل',
      class: 'text-secondary',
    },
    Discharged: {
      label: 'تم الخروج',
      class: 'text-success',
    },
    LAMA: {
      label: 'خرج ضد النصيحة الطبية',
      class: 'text-warning',
    },
    Deceased: {
      label: 'متوفّى',
      class: 'text-dark',
    },
  };

  getStatusLabel(status?: string): string {
    return status && this.admissionStatusMap[status]
      ? this.admissionStatusMap[status].label
      : 'غير معروف';
  }

  getStatusClass(status?: string): string {
    return status && this.admissionStatusMap[status]
      ? this.admissionStatusMap[status].class
      : 'text-dark';
  }
  canEditAdmission(): boolean {
    return (
      this.patientDetails &&
      !['Discharged', 'Deceased'].includes(this.patientDetails.status)
    );
  }

  assignDoctor() {
    this.admissionService
      .assignDoctor(this.selectedAdmissionId, this.assignDoctorForm.value)
      .subscribe({
        next: (res) => {
          console.log(res);
          this.loadAdmissions();
          this.openPatientDetails(this.selectedAdmissionId);
          this.getAdmissionSummary();
          this.messageService.add({
            severity: 'success',
            summary: 'تم التعيين',
            detail: 'تم تعيين الطبيب بنجاح',
          });
        },
        error: (err) => {
          console.log(err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل التعيين',
            detail: 'حدث خطأ أثناء إضافة البيانات',
          });
        },
      });
  }
  addService() {
    this.admissionService
      .addServiceToAddmisssion(
        this.selectedAdmissionId,
        this.addServiceToAddmisssionForm.value,
      )
      .subscribe({
        next: (res) => {
          console.log(res);
          this.loadAdmissions();
          this.openPatientDetails(this.selectedAdmissionId);
          this.getAdmissionSummary();
          this.messageService.add({
            severity: 'success',
            summary: 'تم الاضافة',
            detail: 'تم اضافة الخدمة بنجاح',
          });
        },
        error: (err) => {
          console.log(err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل الاضافة',
            detail: 'حدث خطأ أثناء إضافة البيانات',
          });
        },
      });
  }
  addStatus() {
    this.admissionService
      .updateStatus(this.selectedAdmissionId, this.updateStatusForm.value)
      .subscribe({
        next: (res) => {
          console.log(res);
          this.loadAdmissions();
          this.openPatientDetails(this.selectedAdmissionId);
          this.getAdmissionSummary();
          this.messageService.add({
            severity: 'success',
            summary: 'تم التحديث',
            detail: 'تم تحديث البيانات بنجاح',
          });
        },
        error: (err) => {
          console.log(err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل التحديث',
            detail: 'حدث خطأ أثناء إضافة البيانات',
          });
        },
      });
  }

  addDischarge() {
    this.admissionService
      .dischargeAddmission(
        this.selectedAdmissionId,
        this.updateStatusForm.value,
      )
      .subscribe({
        next: (res) => {
          console.log(res);
          this.loadAdmissions();
          this.openPatientDetails(this.selectedAdmissionId);
          this.getAdmissionSummary();
          this.messageService.add({
            severity: 'success',
            summary: 'تم التحديث',
            detail: 'تم تحديث البيانات بنجاح',
          });
        },
        error: (err) => {
          console.log(err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل التحديث',
            detail: 'حدث خطأ أثناء إضافة البيانات',
          });
        },
      });
  }
  //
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
  getWardName(wardId: number | null | undefined): string {
    if (!wardId) return '—';

    const ward = this.wards?.find((w) => w.id === wardId);
    return ward?.name ?? '—';
  }
  resetForms(form: any) {
    form.reset();
  }
  selectedAdmission: any = null;
  exportAdmissionInvoice(admissionId: number) {
    this.admissionService.getAdmissionById(admissionId).subscribe({
      next: (res) => {
        const details = res.result;

        details.admissionDate = details.admissionDate
          ? new Date(details.admissionDate + 'Z')
          : null;

        details.dischargeDate = details.dischargeDate
          ? new Date(details.dischargeDate + 'Z')
          : null;

        this.selectedAdmission = details;

        setTimeout(() => {
          this.generatePDF();
        }, 100);
      },
      error: (err) => {
        console.error('Error loading admission invoice', err);
      },
    });
  }
  generatePDF() {
    const element = document.getElementById('printablePDFContent');
    if (!element) return;

    const options = {
      margin: 0.3,
      filename: `فاتورة إقامة - ${this.selectedAdmission.patientName}.pdf`,
      image: { type: 'jpeg', quality: 1 },
      html2canvas: {
        scale: 2,
        useCORS: true,
      },
      jsPDF: {
        unit: 'in',
        format: 'a4',
        orientation: 'portrait',
      },
    };

    html2pdf().from(element).set(options).save();
  }
}
