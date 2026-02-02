import { ChangeDetectorRef, Component } from '@angular/core';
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
  emergencyStatuses = [
    { value: 3, text: 'قيد الفحص الطبي' },
    { value: 4, text: 'تحت العلاج' },
    { value: 5, text: 'جاهز للخروج' },
    { value: 6, text: 'تم الخروج' },
    { value: 7, text: 'تم تحويله للعيادات الداخلية' },
    { value: 8, text: 'تم نقله إلى قسم آخر' },
  ];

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
    private messageService: MessageService,
    private cdr: ChangeDetectorRef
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
    this.getEmergencySummary();
    this.getDoctors();
  }
  getActiveEmergencies() {
    this.emergencyService.getEmergencyApps(this.pagingFilterModel).subscribe({
      next: (res: any) => {
        console.log('Full API Response (Active Emergencies):', res);

        // this.activeEmergencies = res.result.data || [];
        this.activeEmergencies = (res.result.data || []).map((emergency: any) => {
          return {
            ...emergency,
            arrivalTime: emergency.arrivalTime ? new Date(emergency.arrivalTime + 'Z') : null,
            dischargeTime: emergency.dischargeTime ? new Date(emergency.dischargeTime + 'Z') : null
          };
        });

        this.total = res.result.totalCount || 0;

        console.log('Active Emergencies:', this.activeEmergencies);
        console.log('Total Active Emergencies:', this.total);

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('فشل جلب الحالات الطارئة:', err);
        this.activeEmergencies = [];
        this.total = 0;
        this.cdr.detectChanges();
      }
    });
  }

  getDoctors() {
    this.doctorService.getDoctors('', 1, 10000).subscribe({
      next: (res: any) => {
        this.doctors = res.result.data;
        console.log('doc', this.doctors);
        // this.total = res.totalCount;
      },
      error: () => { },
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

      case 'UnderTriage':
        return 'تحت التقييم (فرز أولي)';

      case 'UnderAssessment':
        return 'قيد الفحص الطبي';

      case 'UnderTreatment':
        return 'تحت العلاج';

      case 'ReadyForDischarge':
        return 'جاهز للخروج';

      case 'Discharged':
        return 'تم الخروج';

      case 'Admitted':
        return 'تم تحويله للعيادات الداخلية';

      case 'Transferred':
        return 'تم نقله إلى قسم آخر';

      default:
        return 'غير معروف';
    }
  }

  getStatusBadgeClass(status: string): string {
    switch (status) {
      case 'Waiting':
        return 'bg-secondary';

      case 'UnderTriage':
        return 'bg-info text-dark';

      case 'UnderAssessment':
        return 'bg-primary';

      case 'UnderTreatment':
        return 'bg-warning text-dark';

      case 'ReadyForDischarge':
        return 'bg-success';

      case 'Discharged':
        return 'bg-dark';

      case 'Admitted':
        return 'bg-danger';

      case 'Transferred':
        return 'bg-purple';

      default:
        return 'bg-light text-dark';
    }
  }
  emergencyStatus!: any[];

  getEmergencySummary() {
    this.emergencyService.getSummary().subscribe({
      next: (res) => {
        if (!res.isSuccess || !res.result) return;

        const summary = res.result;

        this.emergencyStatus = [
          {
            name: 'في الانتظار',
            count: summary.waiting,
            color: 'linear-gradient(237.82deg, #6C757D 30.69%, #CED4DA 105.5%)',
            back: '#6C757D',
          },
          {
            name: 'تحت التقييم',
            count: summary.underTriage,
            color: 'linear-gradient(237.82deg, #3A86FF 30.69%, #87BFFF 105.5%)',
            back: '#3A86FF',
          },
          {
            name: 'قيد الفحص',
            count: summary.underAssessment,
            color: 'linear-gradient(243.59deg, #8338EC 33.41%, #CDB4DB 96.19%)',
            back: '#8338EC',
          },
          {
            name: 'تحت العلاج',
            count: summary.underTreatment,
            color: 'linear-gradient(236.62deg, #FFBE0B 30.14%, #FFE8A3 83.62%)',
            back: '#FFBE0B',
          },
          {
            name: 'متوسط وقت الانتظار (د)',
            count: summary.avgWaitMinutes,
            color: 'linear-gradient(236.62deg, #FB8500 30.14%, #FFD199 83.62%)',
            back: '#FB8500',
          },
          {
            name: 'متوسط مدة البقاء (د)',
            count: summary.avgStayMinutes,
            color: 'linear-gradient(236.62deg, #06D6A0 30.14%, #C4F8E2 83.62%)',
            back: '#06D6A0',
          },
          // {
          //   name: 'إجمالي حالات اليوم',
          //   count: summary.todayTotal,
          //   color: 'linear-gradient(236.62deg, #0DCAF0 30.14%, #B6EFFB 83.62%)',
          //   back: '#0DCAF0',
          // },
          // {
          //   name: 'تم تنويمهم اليوم',
          //   count: summary.admittedToday,
          //   color: 'linear-gradient(236.62deg, #EF233C 30.14%, #F8B4B4 83.62%)',
          //   back: '#EF233C',
          // },
        ];
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل التحميل',
          detail: 'حدث خطأ أثناء تحميل ملخص الطوارئ',
        });
      },
    });
  }

  //
  emergencyDetails!: any;
  openEmergencyDetails(id: number) {
    this.emergencyService.getEmergencyById(id).subscribe({
      next: (res: any) => {
        console.log("emergencyDetails", res)
        const details = res.result;

        details.arrivalTime = details.arrivalTime ? new Date(details.arrivalTime + 'Z') : null;
        details.dischargeTime = details.dischargeTime ? new Date(details.dischargeTime + 'Z') : null;

        this.emergencyDetails = details;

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
          if (res.isSuccess == true) {
            console.log(res);
            this.getActiveEmergencies();
            this.getEmergencySummary();
            this.messageService.add({
              severity: 'success',
              summary: 'تم التعيين',
              detail: 'تم تعيين الطبيب بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل التحديث',
              detail: res.message,
            });
          }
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
          if (res.isSuccess == true) {
            console.log(res);
            this.getActiveEmergencies();
            this.getEmergencySummary();
            this.messageService.add({
              severity: 'success',
              summary: 'تم التحديث',
              detail: 'تم تحديث الحالة بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل التحديث',
              detail: res.message,
            });
          }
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
  updateStatus() {
    this.emergencyService
      .updateStatus(this.emergencyDetails.id, this.updateStatusForm.value)
      .subscribe({
        next: (res) => {
          if (res.isSuccess == true) {
            console.log(res);
            this.getActiveEmergencies();
            this.getEmergencySummary();
            this.messageService.add({
              severity: 'success',
              summary: 'تم التحديث',
              detail: 'تم تحديث الحالة بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل التحديث',
              detail: res.message,
            });
          }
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
