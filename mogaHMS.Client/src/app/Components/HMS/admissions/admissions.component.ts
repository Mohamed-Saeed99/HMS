import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AdmissionService } from '../../../Services/HMS/admission.service';
import { PagingFilterModel } from '../../../Models/Generics/PagingFilterModel';
import { StaffService } from '../../../Services/HMS/staff.service';
import { MessageService } from 'primeng/api';
import { AppointmentService } from '../../../Services/HMS/appointment.service';
import { getLocaleMonthNames } from '@angular/common';
declare var bootstrap: any;

@Component({
  selector: 'app-admissions',
  templateUrl: './admissions.component.html',
  styleUrls: ['./admissions.component.css'],
})
export class AdmissionsComponent implements OnInit {
  admissions: any[] = [];

  totalRecords = 0;
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 10,
    filterList: [],
  };

  loading = false;

  departments: any[] = [];
  wards: any[] = [];
  rooms: any[] = [];
  beds: any[] = [];
  doctors: any[] = [];
  counts: any = {};
  patientDetails: any = null;
  medicalHistory: any = null;

  admissionForm!: FormGroup;
  assignDoctorForm!: FormGroup;
  addServiceToAddmisssionForm!: FormGroup;
  updateStatusForm!: FormGroup;
  dischargeForm!: FormGroup;
  total: number;
  selectedAdmissionId!: number;
  paymentMethods = [
    { value: 'Cash', label: 'كاش' },
    { value: 'Visa', label: 'فيزا' },
    { value: 'Insurance', label: 'تأمين' },
  ];
  admissionTypes = [
    { value: 'Elective', label: 'دخول مخطط' },
    { value: 'ERTransfer', label: 'تحويل من الطوارئ' },
    { value: 'FromOutpatientClinic', label: 'دخول من العيادة الخارجية' },
    { value: 'Readmission', label: 'إعادة دخول للعيادة' },
    { value: 'ExternalTransfer', label: 'تحويل من مستشفى آخر' },
    { value: 'SurgicalAdmission', label: 'دخول جراحي' },
  ];

  constructor(
    private admissionService: AdmissionService,
    private appointmentService: AppointmentService,
    private fb: FormBuilder,
    private doctorService: StaffService,
    private messageService: MessageService
  ) {
    this.admissionForm = this.fb.group({
      patientName: ['', [Validators.required, Validators.minLength(3)]],
      patientPhone: ['', [Validators.required, Validators.pattern(/^\d{11}$/)]],
      patientBirthDate: ['', Validators.required],
      patientNationalId: [
        '',
        [Validators.required, Validators.pattern(/^\d{14}$/)],
      ],
      patientAddress: ['', Validators.required],
      patientGender: ['Male', Validators.required],

      emergencyContact01: ['', Validators.pattern(/^\d{11}$/)],
      emergencyPhone01: ['', Validators.pattern(/^\d{11}$/)],
      emergencyContact02: ['', Validators.pattern(/^\d{11}$/)],
      emergencyPhone02: ['', Validators.pattern(/^\d{11}$/)],

      admissionType: [0, Validators.required],
      paymentMethod: [1, Validators.required],

      departmentId: [null, Validators.required],
      roomId: [null],
      bedId: [null],

      insuranceCompanyId: [null],
      insuranceCategoryId: [null],
      insuranceNumber: [''],

      healthStatus: [''],
      initialDiagnosis: [''],

      hasCompanion: [false],
      companionName: [''],
      companionNationalId: ['', Validators.pattern(/^\d{14}$/)],
      companionPhone: ['', Validators.pattern(/^\d{11}$/)],

      notes: [''],
    });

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
    this.loadDepartments();
    this.loadRoomsBeds();
    this.loadCounts();
    this.getDoctors();
    this.geteMdicalServices();
  }

  loadAdmissions(): void {
    this.loading = true;
    this.admissionService
      .getAdmissions(
        this.pagingFilterModel.searchText,
        this.pagingFilterModel.currentPage,
        this.pagingFilterModel.pageSize
      )
      .subscribe({
        next: (res: any) => {
          this.admissions = res.result.data;
          console.log('res', this.admissions);

          this.totalRecords = res.totalCount;
          this.loading = false;
        },
        error: () => (this.loading = false),
      });
  }

  onSearch(searchText: string): void {
    this.pagingFilterModel.searchText = searchText;
    this.pagingFilterModel.currentPage = 1;
    this.loadAdmissions();
  }

  changePage(page: number): void {
    this.pagingFilterModel.currentPage = page;
    this.loadAdmissions();
  }

  loadDepartments(): void {
    this.admissionService.getDepartments().subscribe((res) => {
      this.departments = res.result.data;
      console.log('res', this.doctors);
    });
  }

  loadRoomsBeds(): void {
    this.admissionService
      .getRooms()
      .subscribe((res) => (this.rooms = res.result.data));
    this.admissionService
      .getBeds()
      .subscribe((res) => (this.beds = res.result.data));
  }

  loadCounts(): void {
    this.admissionService
      .getCounts()
      .subscribe((res) => (this.counts = res.results));
  }

  getAdmissionById(id: number): void {
    this.admissionService.getAdmissionById(id).subscribe((res) => {
      this.admissionForm.patchValue(res.results);
    });
  }

  addAdmission(): void {
    if (this.admissionForm.invalid) {
      this.admissionForm.markAllAsTouched();
      return;
    }

    this.admissionService.addAdmission(this.admissionForm.value).subscribe({
      next: (res) => {
        this.messageService.add({
          severity: 'success',
          summary: 'تمت الإضافة',
          detail: 'تم إضافة الدخول بنجاح',
        });
        this.loadAdmissions();
        this.admissionForm.reset();
      },
      error: (err) => {
        console.error(' API ERROR:', err);
        this.messageService.add({
          severity: 'error',
          summary: 'فشل الإضافة',
          detail: 'حدث خطأ أثناء إضافة البيانات',
        });
      },
    });
  }

  updateAdmission(): void {
    const formData = new FormData();
    Object.keys(this.admissionForm.value).forEach((key) =>
      formData.append(key, this.admissionForm.value[key])
    );

    this.admissionService
      .updateAdmission(this.selectedAdmissionId, formData)
      .subscribe(() => {
        this.loadAdmissions();
        this.admissionForm.reset();
      });
  }

  deleteAdmission(id: number): void {
    this.admissionService
      .deleteAdmission(id)
      .subscribe(() => this.loadAdmissions());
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
      this.patientDetails = res.result;
      console.log(this.patientDetails);
      this.selectedAdmissionId = this.patientDetails.id;
      console.log(this.selectedAdmissionId);

      const modal = new bootstrap.Modal(
        document.getElementById('inpatientDetailsModal') as HTMLElement
      );
      modal.show();
    });
  }

  // edit
  editAdmission(data: any) {
    this.selectedAdmissionId = data.id;
    this.admissionForm.patchValue({
      patientName: data.patientName,
      patientPhone: data.patientPhone,
      patientGender: data.patientGender,
      patientBirthDate: data.patientBirthDate,
      patientNationalId: data.patientNationalId,
      patientAddress: data.patientAddress,
      departmentId: data.departmentId,
      doctorId: data.doctorId,
      roomId: data.roomId,
      bedId: data.bedId,
      admissionType: data.admissionType,
      paymentMethod: data.paymentMethod,
      companionName: data.companionName,
      companionNationalId: data.companionNationalId,
      companionPhone: data.companionPhone,
      notes: data.notes,
    });
    const modalElement = document.getElementById('editAdmissionModal');
    const modal = new bootstrap.Modal(modalElement);
    modal.show();
  }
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
        this.addServiceToAddmisssionForm.value
      )
      .subscribe({
        next: (res) => {
          console.log(res);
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
        this.updateStatusForm.value
      )
      .subscribe({
        next: (res) => {
          console.log(res);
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
}
