import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AppointmentService } from '../../../../Services/HMS/appointment.service';
import { LabService } from '../../../../Services/HMS/lab.service';
import { PatientService } from '../../../../Services/HMS/patient.service';
import { MessageService } from 'primeng/api';
import { PrintInvoiceComponent } from '../../appointments/print-invoice/print-invoice.component';

@Component({
  selector: 'app-add',
  templateUrl: './add.component.html',
  styleUrl: './add.component.css',
})
export class AddComponent implements OnInit {
  userName = sessionStorage.getItem('fullName');
  currentDate = new Date();
  @ViewChild('printSection', { static: false }) printSectionRef: ElementRef;
  @ViewChild(PrintInvoiceComponent)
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
  appointmentDetailsForm: FormGroup;
  searchFrom!: FormGroup;
  //
  insuranceCompanies!: any;
  departments!: any;
  patients!: any;
  //
  insuranceCategories!: any;
  appointmentType = '';
  //
  selectedServicePrice!: number | null;
  selectedServiceName: string;
  showServicePrice: boolean = false;
  constructor(
    private fb: FormBuilder,
    private appointmentService: AppointmentService,
    private labService: LabService,
    private patientService: PatientService,
    private messageService: MessageService
  ) {
    this.reservationForm = this.fb.group({
      patientName: ['', Validators.required],
      patientPhone: [
        '',
        [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)],
      ],
      gender: ['', Validators.required],

      medicalServiceIds: [[], Validators.required],
      insuranceCompanyId: [null],
      insuranceCategoryId: [null],
      insuranceNumber: [''],

      paymentMethod: ['Cash', Validators.required],

      notes: [''],
    });
    this.searchFrom = this.fb.group({
      phone: ['', Validators.required],
    });
  }
  ngOnInit(): void {
    this.loadPatients();
    this.getServices();
  }
  getServices() {
    this.appointmentService.getServices(1, 10000, '').subscribe({
      next: (data) => {
        this.services = data.result.data.filter((s) => s.scope == 'Lab');
        console.log('Services: ', this.services);
      },
      error: (err) => {
        this.services = [];
      },
    });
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
      paymentMethod: formValue.paymentMethod,

      medicalServiceIds: formValue.medicalServiceIds,

      insuranceCompanyId: formValue.insuranceCompanyId,
      insuranceCategoryId: formValue.insuranceCategoryId,
      insuranceNumber: formValue.insuranceNumber,

      notes: formValue.notes,
    };

    this.labService.addLabOrder(request).subscribe({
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
        this.invoiceData = res.result;
        this.appointmentsSelected = [res.result];

        setTimeout(() => {
          if (this.printInvoice) {
            this.printInvoice.downloadPDF();
          } else {
            console.error('printInvoice undefined');
          }
        }, 50);
        this.reservationForm.reset({
          paymentMethod: 'Cash',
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

  onServiceChange(event: any) {
    const serviceId = +event.target.value;

    if (!serviceId) {
      this.selectedServicePrice = null;
      this.selectedServiceName = null;
      return;
    }

    const selectedService = this.services.find((s: any) => s.id === serviceId);

    this.selectedServicePrice = selectedService?.price ?? null;
    this.selectedServiceName = selectedService?.name ?? null;
    this.showServicePrice = true;

    this.reservationForm.patchValue({
      medicalServiceIds: [serviceId],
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
}
