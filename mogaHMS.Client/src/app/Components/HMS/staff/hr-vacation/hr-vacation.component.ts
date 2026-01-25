import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { GeneralSelectorModel } from '../../../../Models/Generics/GeneralSelectorModel';
import { PagedResponseModel } from '../../../../Models/Generics/PagedResponseModel';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { StaffService } from '../../../../Services/HMS/staff.service';
import { NgbModal, NgbOffcanvas } from '@ng-bootstrap/ng-bootstrap';
import { DatePipe } from '@angular/common';
import { FilterModel, PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { CustomValidators } from '../../../../Services/custom-validators';
import { EmployeeVacationModel } from '../../../../Models/HMS/Staff/EmployeeVacationModel';

@Component({
  selector: 'app-hr-vacation',
  templateUrl: './hr-vacation.component.html',
  styleUrl: './hr-vacation.component.css'
})
export class HrVacationComponent implements OnInit {
  VacationData: any[] = [];
  employeeVacationsData: EmployeeVacationModel[] = [];
  employeeSelectorData: GeneralSelectorModel[] = [];
  vacationTypeSelectorData: GeneralSelectorModel[] = [];

  selectedVacationId: number;
  CategorySearch: any;
  VacationDays: number;
  CategoryName = 'قائمة الموظفين';
  PagingFilterModel: PagingFilterModel = {
    currentPage: 1,
    pageSize: 16,
    filterList: [],
    searchText: ''
  };
  employeeFilter: PagingFilterModel = {
    filterList: [],
    pageSize: 100,
    currentPage: 1,
    searchText: '',
  };
  employeeVacationModel: EmployeeVacationModel = {} as EmployeeVacationModel;
  employeeVacationResponse: PagedResponseModel<EmployeeVacationModel[]> = {
    results: [],
  };
  showLoader: boolean = false;
  showAddLoader: boolean = false;
  public formGroup: FormGroup;
  selectedEmployeeId: number = null;
  alternativeEmployeeId: number = null;
  showAlternativeSelector = false;
  isUpdate: boolean = false;
  employeeVacations: any
  pageSize = 16;
  currentPage = 1;
  total = 0;
  //
  userRole: string | null = null;


  constructor(private modalService: NgbModal,
    private staffService: StaffService,
    private form: FormBuilder,
    private datePipe: DatePipe,
    private offcanvasService: NgbOffcanvas,
    private cdr: ChangeDetectorRef) { }

  ngOnInit(): void {
    this.getActiveEmployeesSelector();
    this.loadVacations();
    this.userRole = sessionStorage.getItem('role');
    this.vacationTypeSelectorData = [
      { name: 'مرضية', value: 'SickLeave' },
      { name: 'طارئة', value: 'EmergencyLeave' },
      { name: 'زواج', value: 'MarriageLeave' },
      { name: 'وفاة', value: 'BereavementLeave' },
      { name: 'وضع', value: 'MaternityLeave' },
      { name: 'سنوية', value: 'AnnualLeave' },
      { name: 'سفر', value: 'TravelLeave' },
      { name: 'دراسية', value: 'StudyLeave' },
      { name: 'أبوة', value: 'PaternityLeave' },
      { name: 'راحة', value: 'RestTime' },
      { name: 'شغل خارجي', value: 'ExternalWork' },
      { name: 'تدريب', value: 'Training' },
      { name: 'مؤتمر', value: 'Conference' },
      { name: 'تطوع عملي', value: 'Volunteering' },
    ];
  }
  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    this.PagingFilterModel.currentPage = page;
    this.loadVacations();
  }

  loadVacations() {
    const model: any = {
      pageNumber: this.PagingFilterModel.currentPage,
      pageSize: this.PagingFilterModel.pageSize,
      searchTerm: this.PagingFilterModel.searchText || '',
      sortBy: 'Id',
      sortDescending: true
    };
    this.staffService.getAllEmployeeVacations(model).subscribe({
      next: (res: any) => {
        this.employeeVacations = res.result.data || [];
        this.total = res.result.totalCount || 0;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('فشل جلب إجازات الموظفين:', err);
        this.employeeVacations = [];
        this.total = 0;
        this.cdr.detectChanges();
      }
    });
  }

  getVacationsByEmployeeId() {
    if (!this.checkEmployee())
      return;

    this.showLoader = true;
    this.staffService.GetVacationsByEmployeeId(this.selectedEmployeeId, this.PagingFilterModel).subscribe(data => {
      console.log('Vacations Data:', data);
      this.employeeVacationResponse.results = data.results;
      this.employeeVacationResponse.totalCount = data.totalCount;
      let obj = this.employeeSelectorData.find(x => x.value == this.selectedEmployeeId);
      if (obj) {
        let period = 0;
        this.employeeVacationResponse.results.forEach(item => {
          period += item.period;
        });
        this.VacationDays = obj.vacationDays - period;
      }

      this.showLoader = false;
    }, err => {
      this.showLoader = false;
    }, () => {
      this.showLoader = false;
    });
  }


  checkEmployee() {
    if (this.selectedEmployeeId == null) { // null أو undefined
      console.log('selectedEmployeeId:', this.selectedEmployeeId);
      alert('من فضلك اختر من قائمة الموظفين');
      return false;
    }

    return true; // موجود رقم
  }



  showAlternativeEmployeeSelector() {
    if (this.showAlternativeSelector == true)
      this.showAlternativeSelector = false;
    else
      this.showAlternativeSelector = true;
  }

  openNewSidePanel(content: any, vacationModel: EmployeeVacationModel = null) {
    if (!this.checkEmployee())
      return;
    this.isUpdate = false;
    this.buildForm();
    if (vacationModel)
      this.fillEditForm(vacationModel);

    this.formGroup.patchValue({ employeeId: this.selectedEmployeeId });
    // this.getVacationTypesSelector();
    this.offcanvasService.open(content, { panelClass: 'add-vacation-panel', position: 'end' });
  }

  buildForm() {
    this.formGroup = this.form.group({
      vacationId: [null],
      employeeId: [null],
      isAlternativeAvailable: [false],
      alternativeEmployeeId: [null],
      notes: [null, [Validators.required]],
      fromDate: [null, [Validators.required]],
      toDate: [null, [Validators.required]],
      lastDayWork: [null, [Validators.required]],
      // notes: [null],
    }, {
      validators: [CustomValidators.endDateGreaterThanStartDate('lastDayWork', 'fromDate', 'يجب ان يكون تاريخ بدء الاجازه بعد اخر يوم عمل'),
      CustomValidators.endDateGreaterThanStartDate('fromDate', 'toDate', 'يجب ان يكون تاريخ انهاء الاجازه بعد البدء')],
    });

    this.formGroup.get('isAlternativeAvailable').valueChanges.subscribe((alternativeEmployeeId) => {
    });
  }

  saveEmployeeVacation() {
    this.employeeVacationModel = this.formGroup.value;
    if (this.employeeVacationModel?.vacationId)
      this.editEmployeeVacation();
    else
      this.addNewEmployeeVacation();
  }

  addNewEmployeeVacation() {
    this.showAddLoader = true;
    this.staffService.AddNewEmployeeVacation(this.selectedEmployeeId, this.employeeVacationModel).subscribe(data => {
      if (data?.isSuccess) {
        this.formGroup?.reset();
        this.offcanvasService?.dismiss();
        this.getVacationsByEmployeeId();
        this.loadVacations();
      }
      else {
      }
      this.showAddLoader = false;
    }, err => {
      this.showAddLoader = false;
    }, () => {
      this.showAddLoader = false;
    });
  }

  editEmployeeVacation() {
    console.log('Editing Employee Vacation:', this.employeeVacationModel);
    this.showAddLoader = true;
    this.staffService.EditEmployeeVacation(this.employeeVacationModel.vacationId, this.employeeVacationModel).subscribe(data => {
      console.log('Edit Vacation Response:', data);
      if (data?.isSuccess) {
        this.formGroup?.reset();
        this.offcanvasService?.dismiss();
        this.loadVacations();
      }
      else {
      }
      this.showAddLoader = false;
    }, err => {
      this.showAddLoader = false;
    }, () => {
      this.showAddLoader = false;
    });
  }
  openEditSidePanel(content: any, vacationModel: EmployeeVacationModel = null) {
    console.log('Opening Edit Side Panel for Vacation Model:', vacationModel);
    this.isUpdate = false;
    this.buildForm();
    if (vacationModel)
      this.fillEditForm(vacationModel);

    this.formGroup.patchValue({ employeeId: this.selectedEmployeeId });
    // this.getVacationTypesSelector();
    this.offcanvasService.open(content, { panelClass: 'add-vacation-panel', position: 'end' });
  }

  // getVacationTypesSelector() {
  //   this.staffService.GetVacationTypesSelector().subscribe((data: GeneralSelectorModel[]) => {
  //     this.vacationTypeSelectorData = data;
  //   });
  // }


  fillEditForm(vacationModel: EmployeeVacationModel) {
    this.isUpdate = true;
    console.log('Editing Vacation Model:', vacationModel);
    this.formGroup.patchValue({
      vacationId: vacationModel.vacationId,
      employeeId: this.selectedEmployeeId,
      notes: vacationModel.notes,
      fromDate: this.datePipe.transform(vacationModel.fromDate, 'yyyy-MM-dd'),
      toDate: this.datePipe.transform(vacationModel.toDate, 'yyyy-MM-dd'),
      lastDayWork: this.datePipe.transform(vacationModel.lastDayWork, 'yyyy-MM-dd'),
      // notes: vacationModel.notes,
    });
  }


  openDeleteModal(content: any, vacationId: number) {
    this.selectedVacationId = vacationId;
    console.log('Selected Vacation ID for deletion:', this.selectedVacationId);
    this.modalService.open(content, { centered: true, size: 'md' });
  }

  getActiveEmployeesSelector() {
    this.staffService.getAllStaff(this.employeeFilter)
      .subscribe((res) => {
        this.employeeSelectorData = res.result.data
          .filter((e: any) => e.status === 'Active')
          .map((e: any) => ({
            value: e.id,
            name: e.fullName
          }));
        // this.total = res.result.totalCount;
        console.log('employeeSelectorData:', this.employeeSelectorData);
      });
  }


  filterChecked(filterItems: FilterModel[]) {
    this.PagingFilterModel.filterList = filterItems;
    this.getVacationsByEmployeeId();
  }

  pageChanged(obj: any) {
    this.PagingFilterModel.currentPage = obj.page;
    this.getVacationsByEmployeeId();
  }

  deleteVacation() {
    this.showAddLoader = true;
    this.staffService.DeleteVacation(this.selectedVacationId).subscribe(data => {
      console.log('Delete Vacation Response:', data);
      if (data?.isSuccess) {
        this.modalService?.dismissAll();
        this.loadVacations();
        // this.getVacationsByEmployeeId();
      }
      else {
      }
      this.showAddLoader = false;
    }, err => {
      this.showAddLoader = false;
    }, () => {
      this.showAddLoader = false;
    });
  }
  mapStatusToArabic(status: string): string {
    switch (status) {
      case 'SickLeave':
        return 'مرضية';
      case 'EmergencyLeave':
        return 'طارئة';
      case 'MarriageLeave':
        return 'زواج';
      case 'BereavementLeave':
        return 'وفاة';
      case 'MaternityLeave':
        return 'وضع';
      case 'AnnualLeave':
        return 'سنوية';
      case 'TravelLeave':
        return 'سفر';
      case 'StudyLeave':
        return 'دراسية';
      case 'PaternityLeave':
        return 'أبوة';
      case 'RestTime':
        return 'راحة';
      case 'ExternalWork':
        return 'شغل خارجي';
      case 'Training':
        return 'تدريب';
      case 'Conference':
        return 'مؤتمر';
      case 'Volunteering':
        return 'تطوع عملي';
      default:
        return 'غير معروف';
    }
  }
  restoreEmployeeVacation(vacationId: number) {
    this.staffService.DeleteVacation(vacationId).subscribe(data => {
      console.log('Delete Vacation Response:', data);
      if (data?.isSuccess) {
        this.modalService?.dismissAll();
        this.loadVacations();
        // this.getVacationsByEmployeeId();
      }
    }
    );
  }

}
