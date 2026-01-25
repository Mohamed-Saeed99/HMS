import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormDropdownModel } from '../../../../Models/Generics/FormDropdownModel';
import { EmployeeContractModel } from '../../../../Models/HMS/Staff/EmployeeContractModel';
import { EmployeePenaltyModel } from '../../../../Models/HMS/Staff/EmployeePenaltyModel';
import { PagedResponseModel } from '../../../../Models/Generics/PagedResponseModel';
import {
  FilterModel,
  PagingFilterModel,
} from '../../../../Models/Generics/PagingFilterModel';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { NgbModal, NgbOffcanvas } from '@ng-bootstrap/ng-bootstrap';
import { DatePipe } from '@angular/common';
import { CustomValidators } from '../../../../Services/custom-validators';
import { StaffService } from '../../../../Services/HMS/staff.service';

@Component({
  selector: 'app-hr-penalty',
  templateUrl: './hr-penalty.component.html',
  styleUrl: './hr-penalty.component.css',
})
export class HrPenaltyComponent implements OnInit {
  TitleList = ['الموارد البشرية', 'الجزاءات'];
  VacationData: any[] = [];
  employeeSelectorData: FormDropdownModel[] = [];
  penaltyTypeSelectorData: any[] = [];
  selectedPenaltyId: number;
  showLoader: boolean = false;
  showAddLoader: boolean = false;
  employeeContract: EmployeeContractModel;
  selectedEmployeeId: number = null;
  isUpdate: boolean = false;
  pagingFilterModel: PagingFilterModel = {
    currentPage: 1,
    pageSize: 16,
    filterList: [],
    searchText: '',
  };
  total = 0;

  employeePenaltyModel: any;
  employeePenaltyFilter: PagingFilterModel = {
    filterList: [],
    pageSize: 100,
    currentPage: 1,
    searchText: '',
  };
  employeePenaltyResponse: PagedResponseModel<EmployeePenaltyModel[]> = {
    results: [],
  };
  penalties: any[] = [];

  public formGroup: FormGroup;
  public formErrors = {
    penaltyId: '',
    employeeId: '',
    punishmentType: '',
    executionDate: '',
    deductionAmount: '',
    reason: '',
  };
  filterList: any[];
  searchText: string;
  //
  userRole: string | null = null;

  constructor(
    private modalService: NgbModal,
    private form: FormBuilder,
    private datePipe: DatePipe,
    private offcanvasService: NgbOffcanvas,
    private staffService: StaffService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.getActiveEmployeesSelector();
    this.loadPenalties();
    this.userRole = sessionStorage.getItem('role');
  }

  loadPenalties() {
    this.staffService
      .getAllPenalties(
        this.pagingFilterModel.searchText,
        this.pagingFilterModel.currentPage,
        this.pagingFilterModel.pageSize,
        this.pagingFilterModel.filterList
      )
      .subscribe({
        next: (res: any) => {
          this.penalties = res.result.data || [];
          this.total = res.result.totalCount || 0;
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('فشل جلب الجزاءات:', err);
          this.penalties = [];
          this.total = 0;
          this.cdr.detectChanges();
        }
      });

  }


  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.loadPenalties();
  }

  getPenaltiesByEmployeeId() {
    if (!this.checkEmployee()) return;

    this.showLoader = true;
    this.staffService
      .GetPenaltiesByEmployeeId(
        this.selectedEmployeeId,
        this.employeePenaltyFilter
      )
      .subscribe(
        (data) => {
          this.employeePenaltyResponse.results = data.results;
          this.employeePenaltyResponse.totalCount = data.totalCount;
          this.showLoader = false;
        },
        (err) => {
          this.showLoader = false;
        },
        () => {
          this.showLoader = false;
        }
      );

    this.getEmployeeContractSalary();
  }

  getEmployeeContractSalary() {
    this.staffService
      .GetEmployeeContractDetails(this.selectedEmployeeId)
      .subscribe((data) => {
        this.employeeContract = data;
      });
  }

  checkEmployee() {
    if (!this.selectedEmployeeId) {
      alert('من فضلك اختر من قائمة الموظفين');
      return false;
    }
    return true;
  }

  openNewSidePanel(content: any, penaltyModel: EmployeePenaltyModel = null) {
    if (!this.checkEmployee()) return;
    this.isUpdate = false;
    this.buildForm();
    if (penaltyModel) this.fillEditForm(penaltyModel);

    this.formGroup.patchValue({ employeeId: this.selectedEmployeeId });
    this.getPenaltyTypesSelector();
    this.offcanvasService.open(content, {
      panelClass: 'add-new-panel',
      position: 'end',
    });
  }

  buildForm() {
    this.formGroup = this.form.group(
      {
        penaltyId: [null],
        employeeId: [null],
        punishmentType: [null, [Validators.required]],
        executionDate: [null, [Validators.required]],
        deductionAmount: [null],
        reason: [null, [Validators.required]],
      },
      {
        validators: [
          CustomValidators.endDateGreaterThanStartDate(
            'lastDayWork',
            'fromDate'
          ),
          CustomValidators.endDateGreaterThanStartDate('fromDate', 'toDate'),
        ],
      }

    );

    // this.formGroup.get('deductionAmount').valueChanges.subscribe(() => {
    //   this.calculateTotalDeduction();
    // });
    this.formGroup.valueChanges.subscribe(values => {
      console.log('Form valueChanges:', values);
    });
  }

  saveEmployeePenalty() {
    console.log('Form Group Value:', this.formGroup.value);
    this.employeePenaltyModel = this.formGroup.value;
    console.log('Saving Penalty Model:', this.employeePenaltyModel);
    if (this.employeePenaltyModel?.penaltyId) this.editEmployeePenalty();
    else this.addNewEmployeePenalty();
  }
  addNewEmployeePenalty() {
    this.showAddLoader = true;
    console.log('Adding Penalty for Employee ID:', this.selectedEmployeeId);

    const penaltyType = this.formGroup.value.punishmentType;
    const executionDate = this.formGroup.value.executionDate
      ? new Date(this.formGroup.value.executionDate).toISOString()
      : new Date().toISOString();

    const formData = new FormData();
    formData.append('StaffId', this.selectedEmployeeId.toString());
    formData.append('PunishmentType', penaltyType);
    formData.append('DeductionReason', this.formGroup.value.reason || '');
    formData.append('DeductionAmount', Number(this.formGroup.value.deductionAmount ?? 0).toString());
    formData.append('PunishmentDate', executionDate);
    formData.append('Notes', this.formGroup.value.notes || '');

    formData.forEach((value, key) => console.log(key, value));
    console.log('Form Data prepared for submission:', this.formGroup.value
    );
    this.staffService.AddNewEmployeePenalty(this.selectedEmployeeId, formData)
      .subscribe({
        next: (data) => {
          if (data?.isSuccess) {
            this.loadPenalties();
            this.formGroup?.reset();
            this.offcanvasService?.dismiss();
            this.getPenaltiesByEmployeeId();
          }
          this.showAddLoader = false;
        },
        error: (err) => {
          console.error('Penalty Add Error:', err);
          this.showAddLoader = false;
        }
      });
  }



  openEditSidePanel(content: any, penaltyModel: any = null) {
    this.isUpdate = false;
    this.buildForm();

    if (penaltyModel) {
      this.fillEditForm(penaltyModel);
      console.log('Editing Penalty Model:', penaltyModel);
    }

    this.formGroup.patchValue({ employeeId: penaltyModel?.staffId || this.selectedEmployeeId });
    this.getPenaltyTypesSelector();

    this.offcanvasService.open(content, {
      panelClass: 'add-new-panel',
      position: 'end',
    });
  }

  editEmployeePenalty() {
    this.showAddLoader = true;

    const formData = new FormData();
    formData.append('StaffId', this.formGroup.value.employeeId.toString());
    formData.append('PunishmentType', this.formGroup.value.punishmentType);
    formData.append('DeductionAmount', (this.formGroup.value.deductionAmount ?? 0).toString());
    formData.append('DeductionReason', this.formGroup.value.reason || '');
    formData.append('PunishmentDate', this.formGroup.value.executionDate);
    formData.append('Notes', this.formGroup.value.notes || '');

    this.staffService.EditEmployeePenalty(this.formGroup.value.penaltyId, formData)
      .subscribe({
        next: () => {
          this.showAddLoader = false;
          this.loadPenalties();
          this.formGroup?.reset();
          this.offcanvasService?.dismiss();
          // this.getPenaltiesByEmployeeId();
        },
        error: (err) => {
          console.error(err.error?.errors);
          this.showAddLoader = false;
        }
      });
  }



  //to do
  getPenaltyTypesSelector() {
    this.penaltyTypeSelectorData = [
      { value: 'Warning', name: 'لفت نظر' },
      { value: 'Deduction', name: 'خصم' }
    ];

  }

  fillEditForm(penaltyModel: any) {
    this.isUpdate = true;
    console.log('Filling Edit Form with Penalty Model:', penaltyModel);
    this.formGroup.patchValue({
      penaltyId: penaltyModel.id,
      // employeeId: this.selectedEmployeeId,
      employeeId: penaltyModel.staffId || this.selectedEmployeeId,
      punishmentType: penaltyModel.punishmentType,
      executionDate: this.datePipe.transform(
        penaltyModel.punishmentDate,
        'yyyy-MM-dd'
      ),
      moneyAmount: penaltyModel.moneyAmount,
      deductionAmount: penaltyModel.deductionAmount,
      reason: penaltyModel.deductionReason,
    });
    console.log('Form Group after patching:', this.formGroup.value);
  }

  openDeleteModal(content: any, penaltyDateId: number) {
    this.selectedPenaltyId = penaltyDateId;
    this.modalService.open(content, { centered: true, size: 'md' });
  }

  getActiveEmployeesSelector() {
    this.staffService.getAllStaff(this.employeePenaltyFilter)
      .subscribe((res) => {
        this.employeeSelectorData = res.result.data
          .filter((e: any) => e.status === 'Active')
          .map((e: any) => ({
            value: e.id,
            name: e.fullName
          }));

        console.log('employeeSelectorData:', this.employeeSelectorData);
      });
  }


  filterChecked(filterItems: FilterModel[]) {
    this.employeePenaltyFilter.filterList = filterItems;
    this.getPenaltiesByEmployeeId();
  }

  pageChanged(obj: any) {
    this.employeePenaltyFilter.currentPage = obj.page;
    this.getPenaltiesByEmployeeId();
  }

  deleteEmployeePenalty() {

    this.showAddLoader = true;
    console.log('Deleting Penalty ID:', this.selectedPenaltyId);
    this.staffService.DeleteEmployeePenalty(this.selectedPenaltyId).subscribe(
      (data) => {
        console.log('Delete Penalty Response:', data);
        if (data?.isSuccess) {
          this.modalService?.dismissAll();
          this.loadPenalties();
        } else {
        }
        this.showAddLoader = false;
      },
      (err) => {
        this.showAddLoader = false;
      },
      () => {
        this.showAddLoader = false;
      }
    );
  }
  restoreEmployeePenalty(id: number) {
    this.showAddLoader = true;
    this.staffService.DeleteEmployeePenalty(id).subscribe(
      (data) => {
        if (data?.isSuccess) {
          this.modalService?.dismissAll();
          this.loadPenalties();
        } else {
        }
        this.showAddLoader = false;
      },
      (err) => {
        this.showAddLoader = false;
      },
      () => {
        this.showAddLoader = false;
      }
    );
  }

  // calculateTotalDeduction() {
  //   let deductionAmount = this.formGroup.get('deductionAmount').value;
  //   let salaryPerHour = 0;
  //   if (deductionAmount == null) deductionAmount = 0;
  //   if (this.employeeContract && this.employeeContract?.basicSalary)
  //     salaryPerHour = this.employeeContract?.basicSalary / 30;
  //   this.formGroup
  //     .get('totalDeduction')
  //     .setValue(
  //       Math.round(
  //         Number(salaryPerHour) +
  //         Number(deductionAmount)
  //       )
  //     );
  // }

  mapStatusToArabic(status: string): string {
    switch (status) {
      case 'Warning':
        return 'لفت نظر';
      case 'Deduction':
        return 'خصم';
      default:
        return 'غير معروف';
    }
  }
}
