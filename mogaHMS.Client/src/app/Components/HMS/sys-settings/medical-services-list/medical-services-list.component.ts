import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { AppointmentService } from '../../../../Services/HMS/appointment.service';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import {
  FilterModel,
  PagingFilterModel,
} from '../../../../Models/Generics/PagingFilterModel';
import { MessageService } from 'primeng/api';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { AdmissionService } from '../../../../Services/HMS/admission.service';
declare var bootstrap: any;
import jsPDF from 'jspdf';
import html2canvas from 'html2canvas';
export enum MedicalServiceScope {
  Outpatient = 0,
  Emergency = 1,
  Inpatient = 2,
  Surgery = 3,
  Lab = 4,
  Radiology = 5,
}
@Component({
  selector: 'app-medical-services-list',
  templateUrl: './medical-services-list.component.html',
  styleUrl: './medical-services-list.component.css',
})
export class MedicalServicesListComponent implements OnInit {
  TitleList = ['إعدادات النظام', 'إدارة الخدمات الطبية'];
  services!: any[];
  total!: number;
  filterForm!: FormGroup;
  serviceForm!: FormGroup;
  serviceDetails!: any;
  //
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  weekDaysEnglish = [
    { day: 'الأحد', value: 'Sunday' },
    { day: 'الإثنين', value: 'Monday' },
    { day: 'الثلاثاء', value: 'Tuesday' },
    { day: 'الأربعاء', value: 'Wednesday' },
    { day: 'الخميس', value: 'Thursday' },
    { day: 'الجمعة', value: 'Friday' },
    { day: 'السبت', value: 'Saturday' },
  ];

  serviceScopes = [
    { label: 'عيادات خارجية', value: MedicalServiceScope.Outpatient },
    { label: 'طوارئ', value: MedicalServiceScope.Emergency },
    { label: 'إقامة داخلية', value: MedicalServiceScope.Inpatient },
    { label: 'عمليات', value: MedicalServiceScope.Surgery },
    { label: 'تحاليل', value: MedicalServiceScope.Lab },
    { label: 'أشعة', value: MedicalServiceScope.Radiology },
  ];

  isFilter = true;
  //
  userRole: string | null = null;
  constructor(
    private appointmentService: AppointmentService,
    private fb: FormBuilder,
    private messageService: MessageService,
    private admissionService: AdmissionService,
    private cdr: ChangeDetectorRef
  ) {
    this.filterForm = this.fb.group({
      SearchText: [''],
    });

    this.filterForm
      .get('SearchText')
      ?.valueChanges.pipe(debounceTime(300), distinctUntilChanged())
      .subscribe((searchText: string) => {
        this.pagingFilterModel.searchText = searchText;
        this.getServices();
      });

    this.serviceForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      price: [null, [Validators.required, Validators.min(1)]],
      departmentId: [null],
      scope: [null, Validators.required],
      weekDays: this.fb.array([this.fb.control(null, Validators.required)]),
    });
  }

  ngOnInit(): void {
    this.getServices();
    this.getDeps();
    this.userRole = sessionStorage.getItem('role');
  }
  get weekDays(): FormArray {
    return this.serviceForm.get('weekDays') as FormArray;
  }
  selectAllDays() {
    if (this.weekDays.length === this.weekDaysEnglish.length) {
      return;
    }

    this.weekDays.clear();

    this.weekDaysEnglish.forEach((day) => {
      this.weekDays.push(this.fb.control(day.value));
    });
  }

  addSchedule() {
    this.weekDays.push(this.fb.control(null, Validators.required));
  }

  removeSchedule(index: number) {
    if (this.weekDays.length > 1) {
      this.weekDays.removeAt(index);
    } else {
      this.messageService.add({
        severity: 'warn',
        summary: 'لا يمكن الحذف',
        detail: 'يجب أن يبقى يوم واحد على الأقل',
      });
    }
  }

  getServices() {
    this.appointmentService
      .getServices(
        this.pagingFilterModel.currentPage,
        this.pagingFilterModel.pageSize,
        this.pagingFilterModel.searchText,
        this.pagingFilterModel.filterList
      )
      .subscribe({
        next: (res: any) => {
          console.log('Full API Response (Services):', res);

          const data = Array.isArray(res?.result?.data) ? res.result.data : [];

          this.services = data.map((service: any) => {
            switch (service.scope) {
              case 'Outpatient':
                service.scope = 'عيادة خارجية';
                break;
              case 'Inpatient':
                service.scope = 'اقامة داخلية';
                break;
              case 'Emergency':
                service.scope = 'طوارئ';
                break;
              case 'Lab':
                service.scope = 'تحاليل';
                break;
              case 'Radiology':
                service.scope = 'أشعة';
                break;
              case 'Surgery':
                service.scope = 'عمليات';
                break;
              default:
                service.scope = service.scope || 'غير محدد';
            }
            return service;
          });

          // ترتيب تنازلي حسب id
          this.services.sort((a: any, b: any) => b.id - a.id);

          this.total = res?.result?.totalCount || 0;

          // تجميع الأيام في سترنج واحد
          this.services.forEach((item: any) => {
            item.days = Array.isArray(item.medicalServiceSchedules)
              ? item.medicalServiceSchedules
                .map((schedule: any) => schedule.weekDay)
                .join(';;;')
              : '';
          });

          console.log('Services:', this.services);
          console.log('Total Services:', this.total);

          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('فشل جلب الخدمات:', err);
          this.services = [];
          this.total = 0;
          this.cdr.detectChanges();
        },
      });
  }

  onPageChange(event: any) {
    const page = event.page !== undefined ? event.page : event;
    console.log('Page Changed To:', page);

    this.pagingFilterModel.currentPage = page;
    this.getServices();
  }
  deps!: any;
  getDeps() {
    this.admissionService.getDepartments().subscribe({
      next: (res: any) => {
        this.deps = res.result.data;
        console.log('Deps : ', this.deps);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  //
  applyFilters(filters: FilterModel[]) {
    this.pagingFilterModel.filterList = filters;
    this.pagingFilterModel.currentPage = 1;
    this.getServices();
  }

  openServiceDetails(serviceId: number) {
    this.appointmentService.getServices().subscribe({
      next: (res) => {
        this.serviceDetails = res.result.data.find(
          (service: any) => service.id === serviceId
        );
        this.weekDays.clear();
        const schedules = this.serviceDetails.medicalServiceSchedules || [];
        if (schedules.length === 0) {
          this.weekDays.push(this.fb.control(null, Validators.required));
        } else {
          schedules.forEach((s: any) => {
            this.weekDays.push(this.fb.control(s.weekDay, Validators.required));
          });
        }

        this.serviceForm.patchValue({
          name: this.serviceDetails.name,
          price: this.serviceDetails.price,
          departmentId: this.serviceDetails.departmentId,
          scope: this.serviceDetails.scope,
        });
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تحميل تفاصيل الخدمة',
        });
      },
    });
  }

  addService() {
    if (this.serviceForm.invalid) {
      this.serviceForm.markAllAsTouched();
      return;
    }

    const formValue = this.serviceForm.getRawValue();

    formValue.weekDays = formValue.weekDays.filter(
      (d: number | null) => d !== null
    );

    this.appointmentService.addService(formValue).subscribe({
      next: (data) => {
        this.getServices();

        console.log('Sent Data:', formValue);
        console.log('Response:', data);

        this.messageService.add({
          severity: 'success',
          summary: 'عملية ناجحة',
          detail: 'تم إضافة الخدمة بنجاح',
        });

        this.resetFormOnClose();
      },
      error: (err) => {
        console.log('Sent Data:', formValue);
        console.log('Error:', err);

        this.messageService.add({
          severity: 'error',
          summary: 'حدث خطأ',
          detail: 'حدث خطأ أثناء إضافة الخدمة',
        });
      },
    });
  }

  onDayChange(index: number) {
    const selectedDay = this.weekDays.at(index).get('weekDay')?.value;
    if (selectedDay && this.isDaySelected(selectedDay, index)) {
      this.messageService.add({
        severity: 'warn',
        summary: 'يوم مكرر',
        detail: 'هذا اليوم تم اختياره بالفعل، اختر يومًا آخر',
      });
      this.weekDays.at(index).get('weekDay')?.setValue('');
    }
  }
  isDaySelected(day: string, currentIndex: number): boolean {
    return this.weekDays.controls.some((control, index) => {
      return index !== currentIndex && control.get('weekDay')?.value === day;
    });
  }
  editService() {
    if (this.serviceForm.invalid) {
      this.serviceForm.markAllAsTouched();
      return;
    }

    const formValue = this.serviceForm.getRawValue();

    formValue.weekDays = formValue.weekDays.filter(
      (d: number | null) => d !== null
    );

    this.appointmentService
      .editService(this.serviceDetails.id, formValue)
      .subscribe({
        next: (data) => {
          this.getServices();
          this.messageService.add({
            severity: 'success',
            summary: 'عملية ناجحة',
            detail: 'تم تعديل الخدمة بنجاح',
          });
          console.log('Sent Data:', formValue);
          console.log('Response:', data);

          setTimeout(() => {
            const modalElement = document.getElementById('editServiceModal');
            if (modalElement) {
              const modalInstance = bootstrap.Modal.getInstance(modalElement);
              modalInstance?.hide();
            }
            this.resetFormOnClose();
          }, 1000);
        },
        error: (err) => {
          this.messageService.add({
            severity: 'error',
            summary: 'حدث خطأ',
            detail: 'حدث خطأ أثناء تعديل الخدمة',
          });
        },
      });
  }

  printServicesPDF() {
    const element = document.getElementById('servicesPdf');

    if (!element) return;

    html2canvas(element, {
      scale: 2,
      useCORS: true,
      allowTaint: false,
      backgroundColor: '#ffffff',
    }).then((canvas) => {
      const imgData = canvas.toDataURL('image/png');

      const pdf = new jsPDF('l', 'mm', 'a4');

      const pageWidth = pdf.internal.pageSize.getWidth();
      const pageHeight = pdf.internal.pageSize.getHeight();

      const imgWidth = pageWidth;
      const imgHeight = (canvas.height * imgWidth) / canvas.width;

      let heightLeft = imgHeight;
      let position = 0;

      pdf.addImage(imgData, 'PNG', 0, position, imgWidth, imgHeight);
      heightLeft -= pageHeight;

      while (heightLeft > 0) {
        position = heightLeft - imgHeight;
        pdf.addPage();
        pdf.addImage(imgData, 'PNG', 0, position, imgWidth, imgHeight);
        heightLeft -= pageHeight;
      }

      pdf.save('قائمة الخدمات الطبية.pdf');
    });
  }
  getArabicDays(days: string): string {
    const map: any = {
      Sunday: 'الأحد',
      Monday: 'الإثنين',
      Tuesday: 'الثلاثاء',
      Wednesday: 'الأربعاء',
      Thursday: 'الخميس',
      Friday: 'الجمعة',
      Saturday: 'السبت',
    };

    return days
      .split(';')
      .filter(Boolean)
      .map((d) => map[d] || d)
      .join(' - ');
  }

  resetFormOnClose() {
    this.serviceForm.reset();
    this.weekDays.clear();
    this.weekDays.push(this.fb.control(null, Validators.required));
  }
}
