import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { trigger, transition, style, animate } from '@angular/animations';
import { AppointmentService } from '../../../../Services/HMS/appointment.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
import { InsuranceService } from '../../../../Services/HMS/insurance.service';
import { SharedService } from '../../../../Services/shared.service';
import { MessageService } from 'primeng/api';
import { PatientService } from '../../../../Services/HMS/patient.service';
import { PrintInvoiceComponent } from '../print-invoice/print-invoice.component';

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
  @ViewChild('printInvoice')
  printInvoice!: PrintInvoiceComponent;

  invoiceData: any;
  appointmentsSelected!: any;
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
  //
  insuranceCategories!: any;
  insurancePlans: any[] = [];
  selectedPlanId!: any;
  appointmentType = '';
  //
  selectedServiceName: string | null = null;
  finalPrice!: number;
  selectedInsurance: any;
  selectedPlan: any;
  selectedCategory: any;
  selectedServicePrice!: number | null;
  showPrice: boolean = false;
  constructor(
    private fb: FormBuilder,
    private appointmentService: AppointmentService,
    private staffService: StaffService,
    private messageService: MessageService,
    private insuranceService: InsuranceService,
    private patientService: PatientService,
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
      isInsurance: [false],
      insuranceCompanyId: [null],
      insurancePlanId: [null],
      insuranceCategoryId: [null],
      insuranceNumber: [''],
      appointmentDate: [''],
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
  ngAfterViewInit() {
    console.log('PrintInvoiceComponent:', this.printInvoice);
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
  pagingFilter = {
    currentPage: 1,
    pageSize: 10000,
    searchTerm: '',
    sortBy: '',
    sortDescending: false,
  };

  getInsuranceCompanies() {
    this.insuranceService.getAllInsurances(this.pagingFilter).subscribe({
      next: (res: any) => {
        this.insuranceCompanies = res.result.data;
      },
      error: (err) => {
        console.error(err);
      },
    });
  }

  onInsuranceCompanyChange() {
    const companyId = this.reservationForm.get('insuranceCompanyId')?.value;

    if (!companyId) {
      this.insuranceCategories = [];
      return;
    }

    this.insuranceService.getInsuranceById(companyId).subscribe((res: any) => {
      const company = res.result;
      this.insurancePlans = company.plans ?? [];
      const activePlan = company.plans?.find((p: any) => p.isActive);

      this.insuranceCategories = activePlan?.categories ?? [];

      this.reservationForm.patchValue({
        insurancePlanId: activePlan?.id ?? null,
        isInsurance: true,
        paymentMethod: 'Insurance',
        insuranceCategoryId: null,
      });
    });
  }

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
      appointmentDate: formValue.appointmentDate,
      medicalServiceIds: formValue.medicalServiceIds,
      isInsurance: formValue.isInsurance,
      insuranceCompanyId: formValue.insuranceCompanyId,
      insuranceCategoryId: formValue.insuranceCategoryId,
      insurancePlanId: formValue.insurancePlanId,
      insuranceNumber: formValue.insuranceNumber,

      chiefComplaint: formValue.chiefComplaint,
      notes: formValue.notes,
    };

    this.appointmentService.createAppointment(request).subscribe({
      next: (res: any) => {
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
        this.invoiceData = res.result;
        this.appointmentsSelected = [res.result];

        setTimeout(() => {
          if (this.printInvoice) {
            this.printInvoice.downloadPDF();
          } else {
            console.error('printInvoice undefined');
          }
        }, 300);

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
  }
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
    const date = this.reservationForm.get('appointmentDate')?.value;
    if (!date) return;

    const weekDay = this.getWeekDay(date);

    this.filteredServices = this.services.filter((service) =>
      service.medicalServiceSchedules?.some((s: any) => s.weekDay === weekDay),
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
    const date = this.reservationForm.get('appointmentDate')?.value;

    if (!serviceId || !date) {
      this.selectedServicePrice = null;
      this.selectedServiceName = null;
      this.showPrice = false;
      return;
    }

    const selectedService = this.filteredServices.find(
      (s: any) => s.id === serviceId,
    );

    this.selectedServicePrice = selectedService?.price ?? null;
    this.selectedServiceName = selectedService?.name ?? null;

    const weekDay = this.getWeekDay(date);

    this.reservationForm.patchValue({
      medicalServiceIds: [serviceId],
      doctorId: null,
    });

    this.filteredDoctors = this.doctors.filter(
      (doctor) =>
        doctor.doctorMedicalServices?.some((ms: any) => ms.id === serviceId) &&
        doctor.doctorSchedules?.some((s: any) => s.weekDay === weekDay),
    );

    this.calculateFinalPrice();
  }

  get hasInsurance(): boolean {
    return !!(
      this.reservationForm.value.insuranceCompanyId &&
      this.reservationForm.value.insurancePlanId &&
      this.reservationForm.value.insuranceCategoryId
    );
  }

  onPlanChanged() {
    const planId = this.reservationForm.value.insurancePlanId;

    this.selectedPlan = this.insurancePlans.find((p) => p.id === planId);

    this.insuranceCategories = this.selectedPlan?.categories ?? [];

    this.reservationForm.patchValue({
      insuranceCategoryId: null,
    });

    this.selectedCategory = null;

    this.calculateFinalPrice();
  }

  onCategoryChanged() {
    const categoryId = this.reservationForm.value.insuranceCategoryId;

    this.selectedCategory = this.insuranceCategories.find(
      (c) => c.id === categoryId,
    );

    this.calculateFinalPrice();
  }

  calculateFinalPrice() {
    if (!this.selectedServicePrice) {
      this.showPrice = false;
      return;
    }

    if (!this.hasInsurance) {
      this.finalPrice = this.selectedServicePrice;
      this.showPrice = true;
      return;
    }

    const plan = this.insurancePlans.find(
      (p) => p.id === this.reservationForm.value.insurancePlanId,
    );

    const category = this.insuranceCategories.find(
      (c) => c.id === this.reservationForm.value.insuranceCategoryId,
    );

    const patientSharePercentage =
      category?.patientSharePercentage ??
      plan?.defaultPatientSharePercentage ??
      100;

    this.finalPrice =
      (this.selectedServicePrice * patientSharePercentage) / 100;

    this.showPrice = true;
  }

  resetForms() {
    this.showPrice = false;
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
