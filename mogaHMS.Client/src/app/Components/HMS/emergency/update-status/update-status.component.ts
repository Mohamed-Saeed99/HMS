import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { trigger, transition, style, animate } from '@angular/animations';
import { AppointmentService } from '../../../../Services/HMS/appointment.service';
import { InsuranceService } from '../../../../Services/HMS/insurance.service';
import { EmergencyService } from '../../../../Services/HMS/emergency.service';
@Component({
  selector: 'app-update-status',
  templateUrl: './update-status.component.html',
  styleUrl: './update-status.component.css',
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
export class UpdateStatusComponent {
  emergencyForm: FormGroup;
  TitleList = ['الطوارئ والإستقبال'];
  insuranceCompanies: any;
  showAdditionalInfo: boolean = false;
  constructor(
    private fb: FormBuilder,
    private emergencyService: EmergencyService,
    private messageService: MessageService
  ) {
    this.emergencyForm = this.fb.group({
      patientName: ['', Validators.required],
      phone: [
        '',
        [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)],
      ],
      gender: ['', Validators.required],
      severity: ['', Validators.required],
      companionName: ['', Validators.required],
      companionNationalId: [
        '',
        [Validators.required, Validators.pattern(/^[0-9]{14}$/)],
      ],
      companionPhone: [
        '',
        [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)],
      ],
      chiefComplaint: [''],
    });
  }

  submitForm() {
    this.emergencyService.addEmergency(this.emergencyForm.value).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          this.messageService.add({
            severity: 'success',
            summary: 'تمت الإضافة',
            detail: 'تم إضافة الدخول بنجاح',
          });
          this.emergencyForm.reset();
        } else {
          this.messageService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
            detail: '' + res.message,
          });
        }
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'فشل الحجز',
          detail: 'حدث خطأ أثناء إنشاء الحجز',
        });
        console.log(this.emergencyForm.value);
      },
    });
  }

  additionalData() {
    this.showAdditionalInfo = !this.showAdditionalInfo;
  }
}
