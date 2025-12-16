import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { trigger, transition, style, animate } from '@angular/animations';
import { AppointmentService } from '../../../../Services/HMS/appointment.service';
import { InsuranceService } from '../../../../Services/HMS/insurance.service';
import { PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { EmergencyService } from '../../../../Services/HMS/emergency.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
declare var bootstrap: any;

@Component({
  selector: 'app-emergency-reception',
  templateUrl: './emergency-reception.component.html',
  styleUrl: './emergency-reception.component.css',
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
export class EmergencyReceptionComponent {
  TitleList = ['الطوارئ'];
  //
  activeEmergencies!: any;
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
  triageForm!: FormGroup;
  updateStatusForm!: FormGroup;
  //
  doctors!: any[];
  constructor(
    private emergencyService: EmergencyService,
    private doctorService: StaffService,
    private fb: FormBuilder,
    private messageService: MessageService
  ) {
    this.assignDoctorForm = this.fb.group({
      doctorId: [null, Validators.required],
    });
    this.triageForm = this.fb.group({
      severity: [null, Validators.required],
      bloodPressure: [null, Validators.required],
      heartRate: [null, Validators.required],
      respiratoryRate: [null, Validators.required],
      temperature: [null, Validators.required],
      oxygenSaturation: [null, Validators.required],
      painScore: [null, Validators.required],
      allergies: [null, Validators.required],
    });
    this.updateStatusForm = this.fb.group({
      status: [null, Validators.required],
      notes: [null],
    });
  }
  ngOnInit() {
    this.getActiveEmergencies();
    this.getDoctors();
  }
  getActiveEmergencies() {
    this.emergencyService.getEmergencyApps().subscribe({
      next: (res: any) => {
        this.activeEmergencies = res.result;
        this.total = (res as any).result.totalCount;
      },
    });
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
  onPageChange(page: any) {
    this.pagingFilterModel.currentPage = page.page;
    this.getActiveEmergencies();
  }

  getSeverityText(severity: string): string {
    switch (severity) {
      case 'Level1_Resuscitation':
        return 'إنعاش فوري';
      case 'Level2_Emergent':
        return 'طارئ جدًا';
      case 'Level3_Urgent':
        return 'طارئ';
      case 'Level4_LessUrgent':
        return 'أقل طوارئ';
      case 'Level5_NonUrgent':
        return 'غير طارئ';
      default:
        return 'غير معروف';
    }
  }

  getSeverityClass(severity: string): string {
    switch (severity) {
      case 'Level1_Resuscitation':
        return 'text-danger fs-6';
      case 'Level2_Emergent':
        return 'text-warning fs-6';
      case 'Level3_Urgent':
        return 'text-info fs-6';
      case 'Level4_LessUrgent':
        return 'text-primary fs-6';
      case 'Level5_NonUrgent':
        return 'text-secondary  fs-6';
      default:
        return 'text-dark';
    }
  }

  getStatusText(status: string): string {
    switch (status) {
      case 'Waiting':
        return 'في الانتظار';
      case 'InProgress':
        return 'قيد الفحص';
      case 'Completed':
        return 'تم الانتهاء';
      case 'Admitted':
        return 'تم نقله إلى العيادات الداخلية';
      case 'Discharged':
        return 'تم الخروج';
      default:
        return 'غير معروف';
    }
  }
  //
  emergencyDetails!: any;
  openEmergencyDetails(id: number) {
    this.emergencyService.getEmergencyById(id).subscribe({
      next: (res: any) => {
        this.emergencyDetails = res.result;
        const modalElement = document.getElementById('emergencyDetailsModal');
        if (modalElement) {
          const modal = new bootstrap.Modal(modalElement);
          modal.show();
        }
      },
    });
  }

  assignDoctor() {
    this.emergencyService
      .assignDoctorToEmergency(
        this.emergencyDetails.id,
        this.assignDoctorForm.value
      )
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
  addTriage() {
    this.emergencyService
      .addTriageToEmergency(this.emergencyDetails.id, this.triageForm.value)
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
}
