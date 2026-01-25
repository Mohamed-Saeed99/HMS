import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormArray } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { InsuranceService } from '../../../../Services/HMS/insurance.service';

@Component({
  selector: 'app-insurance-form',
  templateUrl: './insurance-form.component.html',
  styleUrl: './insurance-form.component.css'
})
export class InsuranceFormComponent {
  insuranceForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private insuranceService: InsuranceService,
    private messageService: MessageService
  ) {
    this.insuranceForm = this.fb.group({
      name: ['', Validators.required],
      code: ['', Validators.required],
      phone: ['', [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)]],
      email: ['', [Validators.required, Validators.email]],

      plan: this.fb.group({
        contractName: ['', Validators.required],
        startDate: ['', Validators.required],
        endDate: ['', Validators.required],
        defaultCoveragePercentage: [null], // نلغي ال Validators
        defaultPatientSharePercentage: [{ value: null, disabled: true }],
        requiresApproval: [false],
        categories: this.fb.array([])
      })
    });

  }

  ngOnInit(): void {
    this.addCategory();

    this.insuranceCategories.valueChanges.subscribe(val => {
      console.log('CATEGORIES VALUE:', val);
      this.updatePatientShare();
    });

    this.insuranceForm.valueChanges.subscribe(val => {
      console.log('FORM VALUE:', val);
      console.log('FORM STATUS:', this.insuranceForm.status);
    });
  }

  addCategory() {
    const category = this.fb.group({
      name: ['', Validators.required],
      coveragePercentage: [null, [Validators.required, Validators.min(0), Validators.max(100)]],
      patientSharePercentage: [{ value: null, disabled: true }]
    });

    category.get('coveragePercentage')?.valueChanges.subscribe(val => {
      const share = (val ?? 0) !== null ? 100 - (val ?? 0) : null;
      category.get('patientSharePercentage')?.setValue(share);
    });


    this.insuranceCategories.push(category);
  }





  get insuranceCategories(): FormArray {
    return this.insuranceForm.get('plan.categories') as FormArray;
  }

  removeCategory(index: number) {
    if (this.insuranceCategories.length <= 1) {
      this.messageService.add({
        severity: 'warn',
        summary: 'تحذير',
        detail: 'يجب أن يكون هناك على الأقل فئة واحدة'
      });
      return;
    }
    this.insuranceCategories.removeAt(index);
  }
  updatePatientShare() {
    this.insuranceCategories.controls.forEach(category => {
      const coverage = category.get('coveragePercentage')?.value;
      if (coverage !== null && coverage !== '') {
        category.get('patientSharePercentage')?.setValue(100 - Number(coverage), { emitEvent: false });
      } else {
        category.get('patientSharePercentage')?.setValue('', { emitEvent: false });
      }
    });
  }

  onSubmit() {
    this.insuranceForm.markAllAsTouched();

    if (this.insuranceForm.invalid) {
      this.messageService.add({
        severity: 'error',
        summary: 'خطأ',
        detail: 'يرجى ملء جميع الحقول المطلوبة بشكل صحيح'
      });
      return;
    }

    const plan = this.insuranceForm.get('plan')?.value;

    if (plan.defaultCoveragePercentage != null) {
      plan.defaultPatientSharePercentage = 100 - plan.defaultCoveragePercentage;
    } else {
      plan.defaultCoveragePercentage = 0;
      plan.defaultPatientSharePercentage = 100;
    }
    plan.categories = plan.categories.map((cat: any) => ({
      ...cat,
      patientSharePercentage: cat.coveragePercentage != null ? 100 - cat.coveragePercentage : 0
    }));

    const payload = {
      ...this.insuranceForm.value,
      plan
    };

    console.log('PAYLOAD TO BACKEND:', payload);

    this.insuranceService.addInsurance(payload).subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: 'تم الإضافة', detail: 'تم إضافة الشركة بنجاح' });
        this.resetForm();
      },
      error: (error) => {
        console.error('Error adding insurance', error);
        this.messageService.add({ severity: 'error', summary: 'فشل الإضافة', detail: 'حدث خطأ أثناء إضافة الشركة' });
      }
    });
  }



  resetForm() {
    this.insuranceForm.reset();
    this.insuranceCategories.clear();
    this.addCategory();
  }
}
