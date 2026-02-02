import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormGroup, FormBuilder, FormArray, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
export declare var bootstrap: any;
import html2pdf from 'html2pdf.js';
import { FilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { FinancialService } from '../../../../Services/HMS/financial.service';
import { StaffService } from '../../../../Services/HMS/staff.service';
import { todayDateValidator } from '../../../../validators/today-date.validator';
import { AdmissionService } from '../../../../Services/HMS/admission.service';

@Component({
  selector: 'app-issue-items',
  templateUrl: './issue-items.component.html',
  styleUrl: './issue-items.component.css',
})
export class IssueItemsComponent implements OnInit {
  filterForm!: FormGroup;
  addPermissionForm!: FormGroup;
  //
  adds: any[] = [];
  total: number = 0;
  pagingFilterModel: any = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  pagingFilterModelSelect: any = {
    pageSize: 1000,
    currentPage: 1,
    filterList: [],
  };
  isFilter: boolean = true;
  allItems: any[] = [];
  stores: any[] = [];
  doctors!: any;
  allRequests: any[] = [];
  jobDeps: any[] = [];
  //
  username = sessionStorage.getItem('fullName');
  userRole: string | null = null;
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

  isEditMode: boolean = false;
  currentMaterialIssuePermissionId: number | null = null;
  printedPermissionData: any;
  documentNumber: number;
  branchName: string;
  storeName: string;
  depName: string;
  constructor(
    private fb: FormBuilder,
    private financialService: FinancialService,
    private staffService: StaffService,
    private cdr: ChangeDetectorRef,
  ) {
    this.filterForm = this.fb.group({
      SearchText: [],
      type: [''],
      responsible: [''],
    });
    this.addPermissionForm = this.fb.group({
      permissionDate: [
        new Date().toISOString().substring(0, 10),
        [todayDateValidator],
      ],
      storeId: ['', Validators.required],
      disbursementRequestId: ['', Validators.required],
      type: ['', Validators.required],
      targetId: ['', Validators.required],
      isAutoIssue: [false],
      items: this.fb.array([this.createItemGroup()]),
      notes: [''],
    });
  }
  ngOnInit(): void {
    this.getItems();
    this.getMaterialIssuePermissions();
    this.getStores();
    this.getDoctors();
    this.getAllRequests();
    this.getDeps();
    this.userRole = sessionStorage.getItem('role');
    //
    this.addPermissionForm
      .get('disbursementRequestId')
      ?.valueChanges.subscribe((id) => {
        if (!id) return;

        this.financialService.getIssueRequestById(id).subscribe((res) => {
          const data = res.result;

          this.addPermissionForm.patchValue({
            type: data.type,
            notes: data.notes,
            storeId: data.storeId ?? null,
          });
          this.onTypeChange();
          setTimeout(() => {
            this.addPermissionForm.patchValue({
              targetId: data.targetId,
            });
          });

          const itemsControl = this.items;
          itemsControl.clear();
          data.items.forEach((item: any) => {
            itemsControl.push(this.createItemGroup(item));
          });
        });
      });
  }
  availableQuantity: number = 0;
  itemIdForStoreBalance: number = 0;
  onStoreSelect() {
    this.fetchStoreBalanceForBOM(this.addPermissionForm.get('storeId')?.value);
  }
  fetchStoreBalanceForBOM(storeId: number) {
    this.items.controls.forEach((ctrl, index) => {
      const itemId = ctrl.get('itemId')?.value;

      this.financialService
        .getItemStoreBalance(itemId, storeId)
        .subscribe((res) => {
          const available = res.result.availableQuantity;
          (this.items.at(index) as FormGroup).patchValue({
            availableQuantity: available,
          });

          console.log(`Item ${itemId} → availableQuantity = `, available);
        });
    });
  }
  createItemGroup(item: any = null): FormGroup {
    const unitPriceValue = item?.priceAfterTax ?? 1;
    const quantityValue = item?.quantity ?? 1;
    const group = this.fb.group({
      itemId: [item?.itemId ?? '', Validators.required],
      unit: [item?.unit ?? '', Validators.required],
      quantity: [quantityValue, [Validators.required, Validators.min(1)]],
      unitPrice: [
        { value: unitPriceValue, disabled: true },
        Validators.required,
      ],
      totalPrice: [quantityValue * unitPriceValue, Validators.required],
      availableQuantity: [this.availableQuantity || 0],
    });
    group.get('quantity')?.valueChanges.subscribe((qty) => {
      const price = group.get('unitPrice')?.value || 0;
      group.get('totalPrice')?.setValue(qty * price, { emitEvent: false });
    });
    return group;
  }

  get items(): FormArray {
    return this.addPermissionForm.get('items') as FormArray;
  }

  addItemRow() {
    this.items.push(this.createItemGroup());
  }

  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }
  applyFilters() {
    this.total = this.adds.length;
  }
  resetFilters() {
    this.filterForm.reset();
    this.applyFilters();
  }
  //

  //
  selectedMaterialIssuePermission: any;
  openMaterialIssuePermissionDetails(id: number) {
    this.financialService.getMaterialIssuePermissionsById(id).subscribe(res => {
      this.selectedMaterialIssuePermission = res.result;

      const modal = new (window as any).bootstrap.Modal(
        document.getElementById('materialIssuePermissionDetailsModal')
      );
      modal.show();
    });
  }

  //
  getMaterialIssuePermissions() {
    this.financialService
      .getMaterialIssuePermissions(this.pagingFilterModel)
      .subscribe((res: any) => {
        console.log('res', res);
        console.log('this.pagingFilterModel', this.pagingFilterModel);
        this.adds = res.result.data;
        this.total = res.result.totalCount;
        console.log('Issues:', this.adds);
        console.log('total:', this.total);

        this.cdr.detectChanges();
      });
  }

  onPageChange(event: any) {
    this.pagingFilterModel.currentPage = event.page;
    this.pagingFilterModel.pageSize =
      event.itemsPerPage || this.pagingFilterModel.pageSize;

    this.getMaterialIssuePermissions();
  }

  getItems() {
    this.financialService
      .getItems(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        this.allItems = res.result.data;
        console.log('Items:', res);
        this.total = res.count;
      });
  }
  getDoctors() {
    this.staffService.getDoctors('', 1, 10000).subscribe({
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
    this.financialService
      .getStores(this.pagingFilterModelSelect)
      .subscribe((res: any) => {
        this.stores = res.result;
        console.log('Stores:', this.stores);
        this.total = res.count;
      });
  }
  getAllRequests() {
    this.financialService.getApprovedIssueRequests().subscribe((res: any) => {
      this.allRequests = res.result.data;
      console.log('Issue Requests:', this.allRequests);
      this.total = res.count;
    });
  }
  getDeps() {
    this.staffService
      .getJobDepartment(
        this.pagingFilterModelSelect.searchText,
        this.pagingFilterModelSelect.currentPage,
        this.pagingFilterModelSelect.pageSize,
        this.pagingFilterModelSelect.filterList,
      )
      .subscribe({
        next: (data: any) => {
          this.jobDeps = data.result;
          console.log('Deps', this.jobDeps);
          this.total = data.totalCount;
        },
        error: (err) => {
          console.error('فشل تحميل بيانات الأقسام:', err);
        },
      });
  }
  //
  addPermission() {
    if (this.addPermissionForm.invalid) {
      this.addPermissionForm.markAllAsTouched();
      return;
    }

    const formData = this.addPermissionForm.getRawValue();

    if (this.isEditMode && this.currentMaterialIssuePermissionId) {
      this.financialService
        .updateMaterialIssuePermission(
          this.currentMaterialIssuePermissionId,
          formData,
        )
        .subscribe({
          next: () => this.getMaterialIssuePermissions(),
          error: (err) => console.error('فشل التعديل:', err),
        });
    } else {
      this.financialService.addMaterialIssuePermission(formData).subscribe({
        next: (res: any) => {
          this.getMaterialIssuePermissions();
          console.log(res);
          this.documentNumber = res.results.number;
          this.branchName = res.results.branchName;
          this.storeName = res.results.storeName;
          this.depName = res.results.jobDepartmentName;
          this.printedPermissionData = {
            ...formData,
            permissionDate: res.results.permissionDate,
            restrictionNumber: res.results.dailyRestriction?.restrictionNumber,
            restrictionDate: res.results.dailyRestriction?.restrictionDate,
            accountingGuidanceName:
              res.results.dailyRestriction?.accountingGuidanceName,
            amount: res.results.dailyRestriction?.amount,
            from: res.results.dailyRestriction?.from,
            to: res.results.dailyRestriction?.to,
            disbursementRequestNumber:
              this.allRequests.find(
                (ar) => ar.id === formData.disbursementRequestId,
              )?.number || '',
            storeName:
              this.stores.find((s) => s.id === formData.storeId)?.name || '',
            depName:
              this.jobDeps.find((j) => j.id === formData.jobDepartmentId)
                ?.name || '',
            itemsNames: formData.items.map((i: any) => {
              const item = this.allItems.find((ai) => ai.id === i.itemId);
              return item?.nameAr || '';
            }),
          };
          setTimeout(() => this.printPDF(), 300);
          this.addPermissionForm.reset();
        },
        error: (err) => console.error('فشل الإضافة:', err),
      });
    }
  }

  printPDF() {
    const element = document.getElementById('printablePermission');
    if (!element) {
      console.error('العنصر غير موجود');
      return;
    }
    element.style.display = 'block';
    const opt = {
      margin: 0.5,
      filename: `إذن_الصرف_${this.documentNumber}.pdf`,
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

  permission!: any;
  editPermission(id: number) {
    this.isEditMode = true;
    this.currentMaterialIssuePermissionId = id;

    this.financialService.getMaterialIssuePermissionsById(id).subscribe({
      next: (data) => {
        this.permission = data.results;
        console.log('Permission:', this.permission);
        this.addPermissionForm.patchValue({
          supplierId: this.permission.supplierId,
          documentNumber: this.permission.documentNumber,
          permissionDate: this.permission.permissionDate,
          notes: this.permission.notes,
          items: this.permission.items,
          storeId: this.permission.storeId,
          purchaseRequestId: this.permission.purchaseRequestId,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addPermissionModal')!,
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات إذن الصرف:', err);
      },
    });
  }
  deletePermission(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من حذف إذن الصرف؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.deleteMaterialIssuePermission(id).subscribe({
          next: () => {
            this.getMaterialIssuePermissions();
          },
          error: (err) => {
            console.error('فشل حذف إذن الصرف:', err);
          },
        });
      }
    });
  }

  //
  dataForRePrint: any;
  rePrintPermission(id: number) {
    this.financialService.getMaterialIssuePermissionsById(id).subscribe({
      next: (res: any) => {
        const data = res.result;
        console.log(data);

        this.dataForRePrint = {
          ...data,
          accountingGuidanceName: data.dailyRestriction?.accountingGuidanceName,
          from: data.dailyRestriction?.from,
          to: data.dailyRestriction?.to,
          amount: data.dailyRestriction?.amount,
          disbursementRequestNumber:
            this.allRequests.find((r) => r.id === data.disbursementRequestId)
              ?.number || '',
          storeName: this.stores.find((s) => s.id === data.storeId)?.name || '',
          jobDepartmentName:
            this.jobDeps.find((j) => j.id === data.jobDepartmentId)?.name || '',
          itemsNames: data.items.map((i: any) => {
            const item = this.allItems.find((ai) => ai.id === i.itemId);
            return item?.nameAr || '';
          }),
        };
        this.documentNumber = data.documentNumber;
        this.addPermissionForm.patchValue({
          supplierId: data.supplierId,
          documentNumber: data.documentNumber,
          permissionDate: data.permissionDate,
          notes: data.notes,
          items: data.items,
          storeId: data.storeId,
          purchaseRequestId: data.purchaseRequestId,
        });

        this.rePrintIssueForm();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات إذن الصرف:', err);
      },
    });
  }

  rePrintIssueForm() {
    const element = document.getElementById('rePrintablePermission');
    if (!element) {
      console.error('العنصر غير موجود');
      return;
    }
    element.style.display = 'block';
    const opt = {
      margin: 0.5,
      filename: `إذن_الصرف_${this.dataForRePrint?.permissionNumber}.pdf`,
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
  targetOptions!: any;
  onTypeChange() {
    const type = this.addPermissionForm.get('type')?.value;

    this.addPermissionForm.get('targetId')?.reset();

    switch (type) {
      case 'StoreTransfer':
        this.targetOptions = this.stores;
        break;

      case 'DepartmentTransfer':
        this.targetOptions = this.jobDeps;
        break;

      case 'DoctorTransfer':
        this.targetOptions = this.doctors;
        break;

      default:
        this.targetOptions = [];
    }
  }
  getDisbursementTypeArabic(type: string): string {
    switch (type) {
      case 'DoctorTransfer':
        return 'صرف لطبيب';
      case 'StoreTransfer':
        return 'تحويل مخازن';
      case 'DepartmentTransfer':
        return 'صرف أقسام';
      case 'Waste':
        return 'هالك / إعدام';
      case 'ShortageFromStockCount':
        return 'عجز جرد';
      default:
        return type;
    }
  }

  //
  resetForm() {
    this.addPermissionForm.reset();
    this.isEditMode = false;
    this.currentMaterialIssuePermissionId = null;
  }
  filterChecked(filters: FilterModel[]) {
    this.pagingFilterModel.currentPage = 1;
    this.pagingFilterModel.filterList = filters;

    const searchFilter = filters.find((f) => f.categoryName === 'SearchText');
    this.pagingFilterModel.searchText = searchFilter
      ? searchFilter.itemValue
      : '';

    console.log('Search Text:', this.pagingFilterModel.searchText);

    this.getMaterialIssuePermissions();
  }
}
