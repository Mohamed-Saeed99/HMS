import {
  Component,
  OnInit,
  ViewChild,
  ElementRef,
  Input,
  ChangeDetectorRef,
} from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { trigger, transition, style, animate } from '@angular/animations';
import { AppointmentService } from '../../../../Services/HMS/appointment.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
import { InsuranceService } from '../../../../Services/HMS/insurance.service';
import { AdmissionService } from '../../../../Services/HMS/admission.service';
import { SharedService } from '../../../../Services/shared.service';
import { MessageService } from 'primeng/api';
import { PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { Router } from '@angular/router';
declare var bootstrap: any;
import html2pdf from 'html2pdf.js';
import { PatientService } from '../../../../Services/HMS/patient.service';

@Component({
  selector: 'app-appointment-form',
  templateUrl: './appointment-form.component.html',
  styleUrl: './appointment-form.component.css',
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
export class AppointmentFormComponent implements OnInit {
  userName = sessionStorage.getItem('fullName');
  currentDate = new Date();
  @ViewChild('printSection', { static: false }) printSectionRef: ElementRef;
  @ViewChild('printInvoiceComponent') printInvoiceComponent: any;

  invoiceData: any;
  showInvoice = false;
  //
  doctors: any[] = [];
  filteredDoctors: any[] = [];
  //
  services: any[] = [];
  filteredServices: any[] = [];
  //
  reservationForm: FormGroup;
  searchFrom!: FormGroup;
  //
  insuranceCompanies!: any;
  departments!: any;
  patients!: any;
  //
  showReceipt: boolean = false;
  submittedData: any = {};
  printInvoiceData: any = {};
  //
  insuranceCategories!: any;
  appointmentType = '';
  //
  selectedServicePrice!: number | null;
  showServicePrice: boolean = false;
  filteredDoctorsByService: any[] = [];
  //
  showAdditionalInfo: boolean = false;
  totalPrice = 0;
  //

  constructor(
    private fb: FormBuilder,
    private appointmentService: AppointmentService,
    private staffService: StaffService,
    private messageService: MessageService,
    private insuranceService: InsuranceService,
    private patientService: PatientService,
    private sharedService: SharedService
  ) {
    this.reservationForm = this.fb.group({
      patientName: ['', Validators.required],
      patientPhone: [
        '',
        [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)],
      ],
      gender: ['', Validators.required],

      appointmentType: ['General', Validators.required],
      doctorId: [null, Validators.required],
      medicalServiceIds: [[], Validators.required],
      insuranceCompanyId: [null],
      insuranceCategoryId: [null],
      insuranceNumber: [''],
      dateOfAppointment: [''],
      paymentMethod: ['Cash', Validators.required],

      chiefComplaint: [''],
      notes: [''],
    });

    this.searchFrom = this.fb.group({
      phone: ['', Validators.required],
    });
  }

  ngOnInit(): void {
    this.loadPatients();
    this.getStaff();
    this.getServices();
    this.getInsuranceCompanies();
  }

  loadPatients() {
    this.patientService.getPatients('', 1, 1000000).subscribe({
      next: (data: any) => {
        this.patients = data.result;
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل التحميل',
          detail: 'حدث خطأ أثناء تحميل البيانات',
        });
      },
    });
  }

  getStaff() {
    this.staffService.getDoctors('', 1, 100000).subscribe({
      next: (data: any) => {
        this.doctors = data.result.data;
        this.filteredDoctors = [];
        console.log('Doctors: ', this.doctors);
      },
      error: (err) => {},
    });
  }

  getServices() {
    this.appointmentService.getServices(1, 10000, '').subscribe({
      next: (data) => {
        this.services = data.result.data.filter((s) => s.scope == 'Outpatient');
        this.filteredServices = [];
        console.log('Services: ', this.services);
      },
      error: (err) => {
        this.services = [];
      },
    });
  }

  getInsuranceCompanies() {
    this.insuranceService.getAllInsurances().subscribe({
      next: (data: any) => {
        this.insuranceCompanies = data.result;
      },
      error: (err) => {},
    });
  }
  // -----------------------------------------------------------------------------------------
  // TODO
  filterServicesByDay() {}

  filterDoctorsByDay() {}

  getArabicDayOfWeek(date: Date): string {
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

  onSubmit() {
    if (this.reservationForm.invalid) {
      this.reservationForm.markAllAsTouched();
      this.messageService.add({
        severity: 'warn',
        summary: 'بيانات ناقصة',
        detail: 'من فضلك أكمل جميع البيانات المطلوبة',
      });
      return;
    }

    const formValue = this.reservationForm.value;

    const request = {
      patientName: formValue.patientName,
      patientPhone: formValue.patientPhone,
      gender: formValue.gender,
      appointmentType: formValue.appointmentType,
      doctorId: formValue.doctorId,
      paymentMethod: formValue.paymentMethod,

      medicalServiceIds: formValue.medicalServiceIds,

      insuranceCompanyId: formValue.insuranceCompanyId,
      insuranceCategoryId: formValue.insuranceCategoryId,
      insuranceNumber: formValue.insuranceNumber,

      chiefComplaint: formValue.chiefComplaint,
      notes: formValue.notes,
    };

    this.appointmentService.createAppointment(request).subscribe({
      next: (res) => {
        if (!res.isSuccess) {
          this.messageService.add({
            severity: 'error',
            summary: 'فشل',
            detail: res.message,
          });
          return;
        }

        this.messageService.add({
          severity: 'success',
          summary: 'تم بنجاح',
          detail: 'تم تسجيل الحجز بنجاح',
        });

        this.reservationForm.reset({
          paymentMethod: 'Cash',
          appointmentType: 'General',
        });
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تسجيل الحجز',
        });
      },
    });
  }

  // To-Do
  createInvoiceObj(apiData: any): any[] {
    if (!apiData) return [];

    const invoices = apiData.medicalServices.map((service: any) => {
      return {
        appointmentNumber: apiData.appointmentNumber || '--',
        patientName: apiData.patientName || '',
        patientPhone: apiData.patientPhone || '',
        medicalServiceName: service.name,
        doctorName: apiData.doctorName || '',
        selectedServicePrice: service.price || 0,
        appointmentDate: apiData.appointmentDate
          ? this.sharedService.getArabicDayAndTimeRange(apiData.appointmentDate)
          : '',
        insuranceCompany: apiData.insuranceCompany || '',
        insuranceNumber: apiData.insuranceNumber || '',
        insuranceCategory: apiData.insuranceCategory || '',
        hospitalPhone: '01000201499',
        hospitalEmail: 'info@elnourelmohamady.com',
      };
    });

    return invoices;
  }

  generatePdf() {
    const element = document.getElementById('printSection');
    if (!element) {
      return;
    }

    const opt = {
      margin: 0,
      filename: `invoice.pdf`,
      image: { type: 'jpeg' as const, quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' as const },
    };
    html2pdf().set(opt).from(element).save();
  }
  patientData!: any;
  searchPatientByPhone() {
    this.patientService
      .getPatientByPhone(this.searchFrom.get('phone').value)
      .subscribe({
        next: (res: any) => {
          if (res.isSuccess) {
            this.patientData = res.result;

            const genderValue =
              this.patientData.gender === 'ذكر'
                ? 'Male'
                : this.patientData.gender === 'أنثى'
                ? 'Female'
                : null;

            this.reservationForm.patchValue({
              patientName: this.patientData.fullName,
              patientPhone: this.patientData.phone,
              gender: genderValue,
            });

            this.messageService.add({
              severity: 'success',
              summary: 'تمت العملية',
              detail: 'تم جلب البيانات بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشلت العملية',
              detail: 'لا يوجد مريض مسجل بهذا الرقم',
            });
          }
        },
      });
  } //
  onDoctorSelected() {
    const doctorId = this.reservationForm.get('doctorId')?.value;
  }

  // onServiceChange(event: any) {
  //   const value = Number(event.target.value);
  //   this.reservationForm.patchValue({
  //     medicalServiceIds: value ? [value] : [],
  //   });
  // }

  // Helpers

  getWeekDay(date: string): string {
    const days = [
      'Sunday',
      'Monday',
      'Tuesday',
      'Wednesday',
      'Thursday',
      'Friday',
      'Saturday',
    ];
    return days[new Date(date).getDay()];
  }

  onDateChange() {
    const date = this.reservationForm.get('dateOfAppointment')?.value;
    if (!date) return;

    const weekDay = this.getWeekDay(date);

    this.filteredServices = this.services.filter((service) =>
      service.medicalServiceSchedules?.some((s: any) => s.weekDay === weekDay)
    );

    this.filteredDoctors = [];
    this.reservationForm.patchValue({
      medicalServiceIds: [],
      doctorId: null,
    });

    console.log('Available Services:', this.filteredServices);
  }

  onServiceChange(event: any) {
    const serviceId = +event.target.value;
    const date = this.reservationForm.get('dateOfAppointment')?.value;

    if (!serviceId || !date) return;

    const weekDay = this.getWeekDay(date);

    this.reservationForm.patchValue({
      medicalServiceIds: [serviceId],
      doctorId: null,
    });

    this.filteredDoctors = this.doctors.filter(
      (doctor) =>
        doctor.doctorMedicalServices?.some((ms: any) => ms.id === serviceId) &&
        doctor.doctorSchedules?.some((s: any) => s.weekDay === weekDay)
    );

    console.log(
      'medicalServiceIds:',
      this.reservationForm.value.medicalServiceIds
    );
  }

  resetForms() {
    this.reservationForm = this.fb.group({
      patientName: [''],
      patientPhone: [''],
      gender: [''],
      insuranceCompanyId: [null],
      insuranceCategoryId: [null],
      insuranceNumber: [''],
      referred: ['no'],
      referredClinic: [''],
      paymentMethod: ['نقدي'],
      emergencyLevel: ['Normal'],
      companionName: [''],
      companionNationalId: [''],
      companionPhone: [''],
    });
  }
}
