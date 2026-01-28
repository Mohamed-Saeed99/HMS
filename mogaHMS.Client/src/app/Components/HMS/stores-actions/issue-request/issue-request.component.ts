import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
declare var bootstrap: any;
import html2pdf from 'html2pdf.js';
import {
  PagingFilterModel,
  FilterModel,
} from '../../../../Models/Generics/PagingFilterModel';
import { FinancialService } from '../../../../Services/HMS/financial.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
import { todayDateValidator } from '../../../../validators/today-date.validator';

@Component({
  selector: 'app-issue-request',
  templateUrl: './issue-request.component.html',
  styleUrl: './issue-request.component.css',
})
export class IssueRequestComponent implements OnInit {
  filterForm!: FormGroup;
  issuseRequestForm!: FormGroup;
  TitleList = ['المخازن', 'طلب صرف'];
  //
  issues: any[] = [];
  allItems: any[] = [];
  jobDeps: any[] = [];
  total = 0;
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  pagingFilterModelSelect: PagingFilterModel = {
    currentPage: 1,
    pageSize: 100,
    filterList: [],
  };
  isFilter: boolean = true;
  isEditMode: boolean = false;
  //
  username = sessionStorage.getItem('fullName');
  userRole: string | null = null;
  selectedIssue: any;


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
  constructor(
    private fb: FormBuilder,
    private financialService: FinancialService,
    private staffService: StaffService,
    private cdr: ChangeDetectorRef
  ) {
    this.issuseRequestForm = this.fb.group({
      date: [new Date().toISOString().substring(0, 10), [todayDateValidator]],
      type: ['', Validators.required],
      targetId: ['', Validators.required],
      notes: [''],
      items: this.fb.array([this.createItemGroup()]),
    });
  }
  ngOnInit(): void {
    this.getIssues();
    this.getItems();
    this.getDoctors();
    this.getStores();
    this.getDeps();
    this.userRole = sessionStorage.getItem('role');
  }
  //
  createItemGroup(): FormGroup {
    return this.fb.group({
      itemId: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
    });
  }
  get items(): FormArray {
    return this.issuseRequestForm.get('items') as FormArray;
  }
  addItemRow() {
    this.items.push(this.createItemGroup());
  }

  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }
  getIssues() {
    this.financialService.getIssueRequests(this.pagingFilterModel).subscribe({

      next: (res: any) => {
        this.issues = res.result.data;
        this.total = res.result.totalCount;
        console.log(this.pagingFilterModel);
        this.cdr.detectChanges();

      },
    });
  }
  //
  getItems() {
    this.financialService
      .getItems(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        this.allItems = res.result.data;
        console.log(this.allItems);
        this.total = res.count;
      });
  }
  getDeps() {
    this.staffService
      .getJobDepartment(
        this.pagingFilterModel.searchText,
        this.pagingFilterModel.currentPage,
        this.pagingFilterModel.pageSize,
        this.pagingFilterModel.filterList
      )
      .subscribe({
        next: (data: any) => {
          this.jobDeps = data.result;
          console.log(this.jobDeps);
          this.total = data.totalCount;
        },
        error: (err) => { },
      });
  }
  targets: any[] = [];
  doctors!: any;
  stores!: any;
  getDoctors() {
    this.staffService.getDoctors('', 1, 1000).subscribe({
      next: (data: any) => {
        this.doctors = data.result.data.map((d: any) => ({
          ...d,
          name: d.fullName,
        }));
        console.log(data);
      },
      error: (err) => {
        console.error('Failed to fetch doctors:', err);
      },
    });
  }
  getStores() {
    this.financialService.getStores(this.pagingFilterModel).subscribe({
      next: (data: any) => {
        this.stores = data.result.data;
        console.log(data);
      },
      error: (err) => {
        console.error('Failed to fetch stores:', err);
      },
    });
  }
  //
  openIssueDetailsModal(id: number) {
    this.financialService.getIssueRequestById(id).subscribe(res => {
      if (res?.isSuccess) {
        console.log('Selected Issue:', res);
        this.selectedIssue = res.result;

        const modal = new (window as any).bootstrap.Modal(
          document.getElementById('issueDetailsModal')
        );
        modal.show();
      }
    });
  }

  onPageChange(page: any) {
    console.log('Page changed to:', page);
    this.pagingFilterModel.currentPage = page.page;
    this.getIssues();
  }
  filterChecked(filters: FilterModel[]) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = filters;

    const searchFilter = filters.find(f => f.categoryName === 'SearchText');
    this.pagingFilterModel.searchText = searchFilter ? searchFilter.itemValue : '';

    console.log('Search Text:', this.pagingFilterModel.searchText); // للتأكد

    this.getIssues(); // استدعاء الداتا بعد تحديث البحث
  }


  //
  currentIssueId: number | null = null;
  savedIssueData: any;
  documentNumber: number;
  addIssueRequest() {
    if (this.issuseRequestForm.invalid) {
      this.issuseRequestForm.markAllAsTouched();
      return;
    }
    const formData = this.issuseRequestForm.value;
    const enrichedItems = formData.items.map((item) => {
      const fullItem = this.allItems.find((i) => i.id === item.itemId);
      return {
        ...item,
        itemNameAr: fullItem?.nameAr || '---',
        itemName: fullItem?.nameEn || '---',
      };
    });

    const enrichedData = {
      ...formData,
      items: enrichedItems,
    };

    if (this.isEditMode && this.currentIssueId) {
      this.financialService
        .updateIssueRequest(this.currentIssueId, formData)
        .subscribe({
          next: () => this.getIssues(),
          error: (err) => console.error('فشل التعديل:', err),
        });
    } else {
      this.financialService.addIssueRequest(formData).subscribe({
        next: (res: any) => {
          this.getIssues();

          this.savedIssueData = enrichedData;
          this.documentNumber = res.results.number;

          console.log('Data ready for printing:', this.savedIssueData);
          this.printIssueForm();
          this.issuseRequestForm.reset();
        },
        error: (err) => console.error('فشل الإضافة:', err),
      });
    }
  }
  issueRequest!: any;
  editIssueRequest(id: number) {
    this.isEditMode = true;
    this.currentIssueId = id;

    this.financialService.getIssueRequestById(id).subscribe({
      next: (data) => {
        this.issueRequest = data.result;
        const formattedDate = this.issueRequest.date
          ? this.issueRequest.date.split('T')[0]
          : null;
        this.issuseRequestForm.patchValue({
          date: formattedDate,
          notes: this.issueRequest.notes,
          items: this.issueRequest.items,
          storeId: this.issueRequest.storeId,
          type: this.issueRequest.type,
        });
        this.onTypeChange();
        setTimeout(() => {
          this.issuseRequestForm.patchValue({
            targetId: this.issueRequest.targetId,
          });
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addIssueModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات طلب الصرف:', err);
      },
    });
  }

  deleteIssueRequest(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من حذف طلب الصرف؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteIssueRequest(id).subscribe({
          next: () => {
            this.getIssues();
          },
          error: (err) => {
            console.error('فشل حذف طلب الصرف:', err);
          },
        });
      }
    });
  }
  //

  getStatusName(type: string): string {
    const map: { [key: string]: string } = {
      Approved: 'تم الموافقة',
      Pending: 'قيد الانتظار',
      Rejected: 'مرفوض',
    };
    return map[type] || type;
  }
  getStatusColor(type: string): string {
    const map: { [key: string]: string } = {
      Approved: '#198654',
      Pending: '#FFA500',
      Rejected: '#dc3545',
    };
    return map[type] || '#000000';
  }
  printIssueForm() {
    const element = document.getElementById('printableIssue');
    if (!element) {
      console.error('العنصر غير موجود');
      return;
    }
    element.style.display = 'block';
    const opt = {
      margin: 0.5,
      filename: `طلب_الصرف_${this.documentNumber}.pdf`,
      image: { type: 'jpeg', quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' },
    };
    html2pdf()
      .set(opt)
      .from(element)
      .save()
      .then(() => {
        element.style.display = 'none';
      })
      .catch((err) => {
        console.error('حدث خطأ أثناء توليد PDF:', err);
        element.style.display = 'none';
      });
  }
  reSavedIssueData: any;
  rePrintIssue(issueId: number) {
    this.financialService.getIssueRequestById(issueId).subscribe({
      next: (res: any) => {
        if (!res.isSuccess) {
          return console.error('حدث خطأ أثناء جلب البيانات');
        }
        const issue = res.result;


        this.reSavedIssueData = {
          number: issue.number,
          date: issue.date,
          jobDepartmentName: issue.jobDepartmentName,
          notes: issue.notes,
          createdBy: issue.audit?.createdBy,
          createdOn: issue.audit?.createdOn,
          items: issue.items.map((item: any) => ({
            itemId: item.itemId,
            itemNameAr: item.itemName,
            quantity: item.quantity,
            unit: item.unit,
          })),
        };
        this.documentNumber = issue.number;
        this.rePrintIssueForm();
      },
      error: (err) => {
        console.error('فشل في استدعاء الطلب:', err);
      },
    });
  }
  rePrintIssueForm() {
    const element = document.getElementById('rePrintableIssue');
    if (!element) {
      console.error('العنصر غير موجود');
      return;
    }
    element.style.display = 'block';
    const opt = {
      margin: 0.5,
      filename: `طلب_الصرف_${this.documentNumber}.pdf`,
      image: { type: 'jpeg', quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' },
    };
    html2pdf()
      .set(opt)
      .from(element)
      .save()
      .then(() => {
        element.style.display = 'none';
      })
      .catch((err) => {
        console.error('حدث خطأ أثناء توليد PDF:', err);
        element.style.display = 'none';
      });
  }
  onTypeChange() {
    const type = this.issuseRequestForm.get('type')?.value;

    this.issuseRequestForm.get('targetId')?.reset();

    switch (type) {
      case 'StoreTransfer':
        this.targets = this.stores;
        break;

      case 'DepartmentTransfer':
        this.targets = this.jobDeps;
        break;

      case 'DoctorTransfer':
        this.targets = this.doctors;
        break;

      default:
        this.targets = [];
    }
  }
  //
  resetForm() {
    this.issuseRequestForm.reset();
    this.isEditMode = false;
    this.currentIssueId = null;
    this.items.clear();
    this.addItemRow();
  }
  getDisbursementRequestTypeName(type: string): string {
    const map: { [key: string]: string } = {
      StoreTransfer: 'تحويل من المخزن',
      DepartmentTransfer: 'تحويل بين الأقسام',
      DoctorTransfer: 'صرف لطبيب',
    };

    return map[type] || type || '---';
  }

}
