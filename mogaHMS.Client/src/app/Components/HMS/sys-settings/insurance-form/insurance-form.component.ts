import { ChangeDetectorRef, Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormArray } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { InsuranceService } from '../../../../Services/HMS/insurance.service';
import { ActivatedRoute } from '@angular/router';
declare var bootstrap: any;

@Component({
  selector: 'app-insurance-form',
  templateUrl: './insurance-form.component.html',
  styleUrl: './insurance-form.component.css'
})
export class InsuranceFormComponent {
  insuranceForm: FormGroup;
  selectedInsuranceId: number | null = null;

  constructor(
    private fb: FormBuilder,
    private insuranceService: InsuranceService,
    private messageService: MessageService,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef
  ) {
    this.insuranceForm = this.fb.group({
      name: ['', Validators.required],
      code: ['', Validators.required],
      phone: ['', [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)]],
      email: ['', [Validators.required, Validators.email]],
      plans: this.fb.array([
        this.initPlan()
      ])
    });
  }
  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    console.log('Route param id:', id);

    if (id) {
      this.selectedInsuranceId = +id;
      this.insuranceService.getInsuranceById(+id).subscribe({
        next: (res) => {
          console.log('Fetched insurance data from backend:', res);
          this.populateForm(res);
        },
        error: (err) => console.error('Error fetching insurance by id:', err)
      });
    } else {
      this.selectedInsuranceId = null;
    }
    console.log('Initial form value:', this.insuranceForm.value);
    this.insuranceForm.valueChanges.subscribe(val => {
      console.log('FORM VALUE:', val);
      console.log('FORM STATUS:', this.insuranceForm.status);
    });
    this.plans.valueChanges.subscribe(val => {
      console.log('PLANS VALUE CHANGED:', val);
    });

  }

  addCategory(planIndex: number, catData?: any) {
    const categoryGroup = this.fb.group({
      name: [catData?.name || ''],
      coveragePercentage: [catData?.coveragePercentage || null],
      patientSharePercentage: [{ value: catData?.patientSharePercentage ?? 100, disabled: true }]
    });
    categoryGroup.get('coveragePercentage')?.valueChanges.subscribe(value => {
      const coverage = Number(value) || 0;
      categoryGroup.get('patientSharePercentage')?.setValue(100 - coverage, { emitEvent: false });
    });
    this.categories(planIndex).push(categoryGroup);
  }
  get insuranceCategories(): FormArray {
    return this.insuranceForm.get('plan.categories') as FormArray;
  }
  removeCategory(planIndex: number, categoryIndex: number) {
    const cats = this.categories(planIndex);
    if (cats.length <= 1) {
      this.messageService.add({
        severity: 'warn',
        summary: 'تحذير',
        detail: 'يجب أن يكون هناك على الأقل فئة واحدة'
      });
      return;
    }
    cats.removeAt(categoryIndex);
  }
  initPlan(): FormGroup {
    return this.fb.group({
      id: [0],
      contractName: ['', Validators.required],
      startDate: ['', Validators.required],
      endDate: ['', Validators.required],
      defaultCoveragePercentage: [0],
      defaultPatientSharePercentage: [{ value: 100, disabled: true }],
      requiresApproval: [false],
      categories: this.fb.array([])
    });
  }
  get plans(): FormArray {
    return this.insuranceForm.get('plans') as FormArray;
  }
  categories(planIndex: number): FormArray {
    return this.plans.at(planIndex).get('categories') as FormArray;
  }
  addPlan(planData?: any) {
    const planGroup = this.fb.group({
      id: [planData?.id || 0],
      contractName: [planData?.contractName || '', Validators.required],
      startDate: [planData?.startDate || '', Validators.required],
      endDate: [planData?.endDate || '', Validators.required],
      defaultCoveragePercentage: [planData?.defaultCoveragePercentage || 0],
      defaultPatientSharePercentage: [{ value: planData?.defaultPatientSharePercentage ?? 100, disabled: true }],
      requiresApproval: [planData?.requiresApproval || false],
      categories: this.fb.array([])
    });

    if (planData?.categories?.length) {
      planData.categories.forEach(cat => this.addCategory(this.plans.length, cat));
    }

    this.plans.push(planGroup);
  }
  removePlan(planIndex: number) {
    if (this.plans.length <= 1) {
      this.messageService.add({
        severity: 'warn',
        summary: 'تحذير',
        detail: 'يجب أن يكون هناك على الأقل خطة واحدة'
      });
      return;
    }
    this.plans.removeAt(planIndex);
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

    const plans = this.plans.value.map((plan: any) => {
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

      return plan;
    });

    const payload = {
      ...this.insuranceForm.value,
      plans
    };
    console.log('PAYLOAD TO BACKEND:', payload);
    this.insuranceService.addInsurance(payload).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'تم الإضافة',
          detail: 'تم إضافة الشركة بنجاح'
        });
        this.resetForm();
      },
      error: (error) => {
        console.error('Error adding insurance', error);
        this.messageService.add({
          severity: 'error',
          summary: 'فشل الإضافة',
          detail: 'حدث خطأ أثناء إضافة الشركة'
        });
      }
    });
  }
  resetForm() {
    this.insuranceForm.reset();
    this.insuranceCategories.clear();
  }

  editInsurance(insuranceId: number) {
    this.insuranceService.getInsuranceById(insuranceId).subscribe({
      next: (res: any) => {
        this.populateForm(res);
      },
      error: (err) => {
        console.error('Error fetching insurance:', err);
      }
    });
  }

  populateForm(data: any) {
    console.log('Populating form with data:', data);
    const company = data.result;
    if (!company) return;
    this.insuranceForm.patchValue({
      name: company.name,
      code: company.code,
      phone: company.phone,
      email: company.email
    });
    this.plans.clear();
    if (company.plans?.length) {
      company.plans.forEach((plan, planIndex) => {
        const planGroup = this.fb.group({
          id: [plan.id || 0],
          contractName: [plan.contractName || '', Validators.required],
          startDate: [plan.startDate || '', Validators.required],
          endDate: [plan.endDate || '', Validators.required],
          defaultCoveragePercentage: [plan.defaultCoveragePercentage || 0],
          defaultPatientSharePercentage: [{ value: plan.defaultPatientSharePercentage ?? 100, disabled: true }],
          requiresApproval: [plan.requiresApproval || false],
          categories: this.fb.array([])
        });
        if (plan.categories?.length) {
          plan.categories.forEach((cat, catIndex) => {
            const catGroup = this.fb.group({
              name: [cat.name || ''],
              coveragePercentage: [cat.coveragePercentage || 0],
              patientSharePercentage: [{ value: cat.patientSharePercentage ?? 100, disabled: true }]
            });
            catGroup.get('coveragePercentage')?.valueChanges.subscribe(value => {
              const coverage = Number(value) || 0;
              catGroup.get('patientSharePercentage')?.setValue(100 - coverage, { emitEvent: false });
            });

            (planGroup.get('categories') as FormArray).push(catGroup);
          });
        }

        this.plans.push(planGroup);
      });
    }
    console.log('Form populated:', this.insuranceForm.value);
  }
  onUpdate() {
    if (!this.selectedInsuranceId || this.insuranceForm.invalid) return;

    const payload = this.preparePayload();
    this.insuranceService.updateInsurance(this.selectedInsuranceId, payload).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'تم التعديل',
          detail: 'تم تعديل بيانات الشركة بنجاح'
        });
      },
      error: (err) => {
        console.error(err);
        this.messageService.add({
          severity: 'error',
          summary: 'فشل التعديل',
          detail: 'حدث خطأ أثناء تعديل البيانات'
        });
      }
    });
  }
  preparePayload() {
    const plans = this.plans.value.map((plan: any) => {
      plan.defaultPatientSharePercentage = 100 - (plan.defaultCoveragePercentage || 0);
      plan.categories = plan.categories.map((cat: any) => ({
        ...cat,
        patientSharePercentage: 100 - (cat.coveragePercentage || 0)
      }));
      return plan;
    });

    return {
      ...this.insuranceForm.value,
      plans
    };
  }
}
