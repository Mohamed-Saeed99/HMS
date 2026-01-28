import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { SettingService } from '../../../../Services/HMS/setting.service';

@Component({
  selector: 'app-basic-data',
  templateUrl: './basic-data.component.html',
  styleUrl: './basic-data.component.css',
})
export class BasicDataComponent {
  settingsForm!: FormGroup;
  accounts: any[] = [];
  constructor(
    private fb: FormBuilder,
    private settingsService: SettingService,
    private toast: MessageService,
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadSettings();
    this.getAccounts();
  }
  getAccounts() {
    this.settingsService.GetAccountsSelector().subscribe({
      next: (res: any) => {
        this.accounts = res.result;
        console.log('Accounts:', this.accounts);
      },
      error: (err: any) => {
        console.log(err);
      },
    });
  }
  get f() {
    return this.settingsForm.controls;
  }

  private initForm(): void {
    this.settingsForm = this.fb.group({
      shiftRevenueAccountId: [null, Validators.required],
      mainStoreId: [null, Validators.required],
      inventoryGainAccountId: [null, Validators.required],
      inventoryLossAccountId: [null, Validators.required],
      suppliersAccountId: [null, Validators.required],
      doctorsAccountId: [null, Validators.required],
      revenueExpenditureAccountId: [null, Validators.required],
      benchmark: [null, [Validators.required, Validators.min(1)]],
    });
  }

  private loadSettings(): void {
    this.settingsService.getBasicData().subscribe((res) => {
      if (res.isSuccess && res.result) {
        this.settingsForm.patchValue(res.result);
      }
    });
  }

  onSubmit(): void {
    if (this.settingsForm.invalid) return;

    this.settingsService
      .saveBasicData(this.settingsForm.value)
      .subscribe((res) => {
        if (res.isSuccess) {
          this.toast.add({
            severity: 'success',
            summary: 'تم الحفظ',
            detail: 'تم حفظ الإعدادات بنجاح',
          });
        } else {
          this.toast.add({
            severity: 'error',
            summary: 'خطأ',
            detail: res.message,
          });
        }
      });
  }
}
