import { regexList } from './../../../../Services/custom-validators';
import { Component } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { AdmissionService } from '../../../../Services/HMS/admission.service';
import { MessageService } from 'primeng/api';
import { PatientService } from '../../../../Services/HMS/patient.service';

@Component({
  selector: 'app-add',
  templateUrl: './add.component.html',
  styleUrl: './add.component.css',
})
export class AddComponent {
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
  healthStatus = [
    { value: 'Stable', label: 'مستقر ' },
    { value: 'Unstable', label: 'غير مستقر ' },
    { value: 'Critical', label: 'حالة حرجة ' },
    { value: 'Unconscious', label: 'فاقد الوعي' },
    { value: 'Bleeding', label: 'نزيف نشط' },
    { value: 'Trauma', label: 'إصابة / حادث' },
  ];

  beds: any[] = [];
  rooms: any[] = [];
  departments: any[] = [];
  patientData!: any;
  admissionForm!: FormGroup;
  searchFrom!: FormGroup;
  constructor(
    private admissionService: AdmissionService,
    private patientService: PatientService,
    private messageService: MessageService,
    private fb: FormBuilder
  ) {
    const minBirthDate = new Date(1920, 0, 1);
    const maxBirthDate = new Date(2026, 0, 1);
    this.admissionForm = this.fb.group({
      patientName: ['', [Validators.required, Validators.minLength(3)]],
      patientPhone: ['', [Validators.required, Validators.pattern(/^\d{11}$/)]],
      patientBirthDate: [
        '',
        [
          Validators.required,
          this.minDateValidator(minBirthDate),
          this.maxDateValidator(maxBirthDate),
        ],
      ],
      patientNationalId: [
        '',
        [Validators.required, Validators.pattern(/^\d{14}$/)],
      ],
      patientAddress: ['', Validators.required],
      patientGender: ['', Validators.required],

      admissionType: ['Elective', Validators.required],
      paymentMethod: ['Cash', Validators.required],

      departmentId: [null, Validators.required],
      roomType: [''],
      roomId: [null],
      bedId: [null],

      insuranceCompanyId: [null],
      insuranceCategoryId: [null],
      insuranceNumber: [''],

      healthStatus: ['Unstable'],
      initialDiagnosis: [''],

      hasCompanion: [false],
      companionName: [''],
      companionNationalId: ['', Validators.pattern(/^\d{14}$/)],
      companionPhone: ['', Validators.pattern(/^\d{11}$/)],

      notes: [''],
    });
    this.searchFrom = this.fb.group({
      phone: ['', Validators.required],
    });
  }
  ngOnInit() {
    this.loadDepartments();
    this.loadRoomsBeds();
  }
  loadDepartments(): void {
    this.admissionService.getDepartments().subscribe((res) => {
      this.departments = res.result.data;
      console.log('res', this.departments);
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

  addAdmission(): void {
    if (this.admissionForm.invalid) {
      this.admissionForm.markAllAsTouched();
      return;
    }

    this.admissionService.addAdmission(this.admissionForm.value).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          this.messageService.add({
            severity: 'success',
            summary: 'تمت الإضافة',
            detail: 'تم إضافة الدخول بنجاح',
          });
          this.admissionForm.reset();
        } else {
          this.messageService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
            detail: '' + res.message,
          });
        }
      },
      error: (err) => {
        console.error(' API ERROR:', err);
        this.messageService.add({
          severity: 'error',
          summary: 'فشل الإضافة',
          detail: '' + err.message,
        });
      },
    });
  }
  searchPatientByPhone() {
    this.patientService
      .getPatientByPhone(this.searchFrom.get('phone').value)
      .subscribe({
        next: (res: any) => {
          if (res.isSuccess) {
            this.patientData = res.result;

            const genderValue =
              this.patientData.gender === 'ذكر'
                ? 0
                : this.patientData.gender === 'أنثى'
                ? 1
                : null;

            this.admissionForm.patchValue({
              patientName: this.patientData.fullName,
              patientPhone: this.patientData.phone,
              patientGender: genderValue,
              patientAddress: this.patientData.address,
              patientNationalId: this.patientData.nationalId,
              patientBirthDate: this.patientData.dateOfBirth,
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
  selectedDailyPrice!: any;
  filteredRooms!: any;
  filteratedBeds!: any;
  onRoomTypeChange() {
    const selectedRoomType = this.admissionForm.get('roomType')?.value;
    if (selectedRoomType) {
      this.filteredRooms = this.rooms.filter(
        (room: any) => room.type === selectedRoomType
      );
      this.admissionForm.get('roomId')?.enable();
    } else {
      this.filteredRooms = [];
      this.admissionForm.get('roomId')?.disable();
    }
    this.admissionForm.get('roomId')?.setValue('');
  }
  onRoomChange() {
    const selectedRoomId = this.admissionForm.get('roomId')?.value;
    const selectedRoom = this.rooms.find(
      (room: any) => room.id === +selectedRoomId
    );
    console.log(selectedRoom);
    this.selectedDailyPrice = selectedRoom ? selectedRoom.dailyPrice : null;
    console.log(this.selectedDailyPrice);
    if (selectedRoomId) {
      this.filteratedBeds = this.beds.filter(
        (bed: any) => bed.roomId === +selectedRoomId
      );
      this.admissionForm.get('bedId')?.enable();
    } else {
      this.filteratedBeds = [];
      this.admissionForm.get('bedId')?.disable();
    }
    this.admissionForm.get('bedId')?.setValue('');
  }
  minDateValidator(minDate: Date): ValidatorFn {
    return (control: AbstractControl): { [key: string]: any } | null => {
      if (!control.value) {
        return null;
      }
      const inputDate = new Date(control.value);
      if (inputDate < minDate) {
        return { minDate: { value: control.value } };
      }
      return null;
    };
  }
  maxDateValidator(maxDate: Date): ValidatorFn {
    return (control: AbstractControl): { [key: string]: any } | null => {
      if (!control.value) {
        return null;
      }
      const inputDate = new Date(control.value);
      if (inputDate > maxDate) {
        return { maxDate: { value: control.value } };
      }
      return null;
    };
  }
}
