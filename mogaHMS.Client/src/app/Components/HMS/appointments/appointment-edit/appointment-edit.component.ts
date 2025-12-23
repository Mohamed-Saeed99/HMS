import { Component, ElementRef, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AppointmentService } from '../../../../Services/HMS/appointment.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
import { InsuranceService } from '../../../../Services/HMS/insurance.service';
import { PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { ActivatedRoute, Router } from '@angular/router';
import { trigger, transition, style, animate } from '@angular/animations';
import { MessageService } from 'primeng/api';
import { PrintInvoiceComponent } from '../print-invoice/print-invoice.component';

@Component({
  selector: 'app-appointment-edit',
  templateUrl: './appointment-edit.component.html',
  styleUrl: './appointment-edit.component.css',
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
export class AppointmentEditComponent {
  selectedAppointment: any;
  totalPrice: number = 0;
  appointmentId!: number;
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 100,
    filterList: [],
  };
  @ViewChild('printSection', { static: false }) printSectionRef: ElementRef;
  @ViewChild(PrintInvoiceComponent)
  printInvoice!: PrintInvoiceComponent;
  reservationForm!: FormGroup;
  showServicePrice: boolean = false;
  selectedServicePrice!: number;
  selectedServiceName!: string;
  services!: any[];
  filteredServices!: any[];
  filteredDoctorsByService!: any[];
  doctors!: any[];
  filteredDoctors!: any[];
  insuranceCompanies!: any[];
  insuranceCategories!: any[];
  selectedAppointmentType!: string;

  constructor(
    private fb: FormBuilder,
    private appointmentService: AppointmentService,
    private staffService: StaffService,
    private insuranceService: InsuranceService,
    private activ: ActivatedRoute,
    private router: Router,
    private route: ActivatedRoute,
    private messageService: MessageService
  ) {
    this.activ.params.subscribe((params: any) => {
      this.appointmentId = params.id;
    });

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
      appointmentDate: [''],
      paymentMethod: ['Cash', Validators.required],

      chiefComplaint: [''],
      notes: [''],
    });

    this.getAppointmentById();
  }
  ngOnInit(): void {
    this.getStaff();
    this.getServices();
    this.getInsuranceCompanies();
    const appointmentId = this.route.snapshot.paramMap.get('id');
    if (appointmentId) {
      this.loadAppointment(appointmentId);
    }
  }

  loadAppointment(id: string) {
    this.appointmentService.getAppointmentById(+id).subscribe({
      next: (res: any) => {
        this.selectedAppointment = res.result;

        console.log('Appointment loaded: ', this.selectedAppointment);

        if (this.selectedAppointment?.medicalServices?.length) {
          this.totalPrice = this.selectedAppointment.medicalServices.reduce(
            (sum: number, item: any) => sum + (item.medicalServicePrice || 0),
            0
          );
        }
      },
      error: (err) => {
        console.error('Failed to load appointment', err);
      },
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

  getStaff() {
    this.staffService.getDoctors('', 1, 10000).subscribe({
      next: (data: any) => {
        this.doctors = data.result.data;
        this.filteredDoctors = this.doctors;
      },
      error: (err) => {},
    });
  }

  getInsuranceCompanies() {
    this.insuranceService.getAllInsurances().subscribe({
      next: (data) => {
        this.insuranceCompanies = data.results;
      },
      error: (err) => {},
    });
  }
  getAppointmentById() {
    this.appointmentService
      .getAppointmentById(this.appointmentId)
      .subscribe((res: any) => {
        const a = res.result;

        this.reservationForm.patchValue({
          patientName: a.patientName,
          patientPhone: a.patientPhone,
          gender: a.gender === 'ذكر' ? 'Male' : 'Female',

          appointmentType: 'General',
          doctorId: a.doctorId,

          medicalServiceIds: a.medicalServiceId ?? null,

          appointmentDate: this.formatDateForInput(a.appointmentDate),

          insuranceCompanyId: a.insuranceCompanyId ?? null,
          insuranceCategoryId: a.insuranceCategoryId ?? null,
          insuranceNumber: a.insuranceNumber ?? '',

          paymentMethod: a.paymentMethod ?? 'Cash',
          chiefComplaint: a.reason ?? '',
        });
        this.onServiceChange({ target: { value: a.medicalServiceId } });
        this.onDateChange();
      });
  }
  private formatDateForInput(date: string): string {
    return date ? date.split('T')[0] : '';
  }
  invoiceData!: any;
  appointmentsSelected!: any;
  onSubmit() {
    const formData = this.reservationForm.value;
    this.appointmentService
      .editAppointment(this.appointmentId, formData)
      .subscribe({
        next: (res: any) => {
          this.messageService.add({
            severity: 'success',
            summary: 'تم تحديث الحجز',
            detail: 'تم تحديث الحجز بنجاح',
          });
          this.invoiceData = res.result;
          this.appointmentsSelected = [res.result];

          setTimeout(() => {
            if (this.printInvoice) {
              this.printInvoice.downloadPDF();
            } else {
              console.error('printInvoice undefined');
            }
          }, 0);
        },
        error: (err) => {
          this.messageService.add({
            severity: 'error',
            summary: 'فشل تحديث الحجز',
            detail: 'حدث خطأ أثناء تحديث الحجز',
          });
        },
      });
  }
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
    const date = this.reservationForm.get('appointmentDate')?.value;

    if (!serviceId || !date) {
      this.selectedServicePrice = null;
      this.selectedServiceName = null;
      return;
    }

    const selectedService = this.filteredServices.find(
      (s: any) => s.id === serviceId
    );

    this.selectedServicePrice = selectedService?.price ?? null;
    this.selectedServiceName = selectedService?.name ?? null;
    this.showServicePrice = true;
    const weekDay = this.getWeekDay(date);

    this.reservationForm.patchValue({
      medicalServiceIds: serviceId,
      doctorId: null,
    });

    this.filteredDoctors = this.doctors.filter(
      (doctor) =>
        doctor.doctorMedicalServices?.some((ms: any) => ms.id === serviceId) &&
        doctor.doctorSchedules?.some((s: any) => s.weekDay === weekDay)
    );
  }
}
