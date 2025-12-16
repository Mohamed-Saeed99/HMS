import { Component, OnInit } from '@angular/core';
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
  isFilter = true;
  constructor(
    private appointmentService: AppointmentService,
    private fb: FormBuilder,
    private messageService: MessageService,
    private admissionService: AdmissionService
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
      price: [
        '',
        [
          Validators.required,
          Validators.pattern('^[0-9]*$'),
          Validators.min(1),
        ],
      ],
      type: ['', Validators.required],
      weekDays: this.fb.array([this.createSchedule()]),
      departmentId: ['', Validators.required],
    });
  }

  ngOnInit(): void {
    this.getServices();
    this.getDeps();
  }
  get weekDays(): FormArray {
    return this.serviceForm.get('weekDays') as FormArray;
  }
  createSchedule(weekDay: string = ''): FormGroup {
    return this.fb.group({
      weekDay: [weekDay, Validators.required],
    });
  }

  addSchedule() {
    this.weekDays.push(this.createSchedule());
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
        next: (res) => {
          console.log("rees", res)
          this.services = res.result.data.map((service: any) => {
            switch (service.type) {
              case 'General':
                service.serviceType = 'كشف';
                break;
              case 'Consultation':
                service.serviceType = 'استشارة';
                break;
              case 'Screening':
                service.serviceType = 'تحاليل';
                break;
              case 'MRI':
                service.serviceType = 'أشعة رنين';
                break;
              case 'Panorama':
                service.serviceType = 'أشعة بانوراما';
                break;
              case 'XRay':
                service.serviceType = 'أشعة عادية';
                break;
              case 'CTScan':
                service.serviceType = 'أشعة مقطعية';
                break;
              case 'Ultrasound':
                service.serviceType = 'أشعة سونار';
                break;
              case 'Echo':
                service.serviceType = 'أشعة إيكو';
                break;
              case 'Mammogram':
                service.serviceType = 'أشعة ماموجرام';
                break;
              case 'Surgery':
                service.serviceType = 'عمليات';
                break;
            }
            return service;
          });
          this.services.sort((a, b) => b.id - a.id);
          this.total = res.result.totalCount;
          this.services.forEach((item) => {
            item.days = item.medicalServiceSchedules
              .map((schedule) => schedule.weekDay)
              .join(';;;');
          });

          console.log(this.services);
        },
        error: (err) => {
          this.services = [];
        },
      });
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
        console.log("res", res)
        this.serviceDetails = res.result.data.find(
          (service: any) => service.id === serviceId
        );
        console.log(this.serviceDetails);
        this.weekDays.clear();
        const schedules = this.serviceDetails.medicalServiceSchedules || [];
        if (schedules.length === 0) {
          this.weekDays.push(this.createSchedule());
        } else {
          schedules.forEach((schedule: any) => {
            this.weekDays.push(this.createSchedule(schedule.weekDay));
          });
        }
        this.serviceForm.patchValue({
          name: this.serviceDetails.name,
          price: this.serviceDetails.price,
          type: this.serviceDetails.type,
          weekDays: this.serviceDetails.medicalServiceSchedules.map(
            (schedule: any) => ({ weekDay: schedule.weekDay })
          ),
          departmentId: this.serviceDetails.departmentId,
        });
      },
      error: (err) => {
        console.error('Error fetching services:', err);
        this.messageService.add({
          severity: 'error',
          summary: 'حدث خطأ',
          detail: 'حدث خطأ أثناء تحميل تفاصيل الخدمة',
        });
      },
    });
  }
  onPageChange(page: number) {
    this.pagingFilterModel.currentPage = page;
    this.getServices();
  }
  addService() {
    if (this.serviceForm.invalid) {
      this.serviceForm.markAllAsTouched();
      return;
    }
    const formValue = this.serviceForm.getRawValue();
    formValue.weekDays = formValue.weekDays
      .filter((s: any) => s.weekDay && s.weekDay.trim() !== '')
      .map((s: any) => s.weekDay);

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

        this.serviceForm.reset();
        this.weekDays.clear();
        this.weekDays.push(this.createSchedule());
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
    const rawData = this.serviceForm.value;
    const payload = {
      ...rawData,
      weekDays: rawData.weekDays.map((d: any) => d.weekDay),
    };

    this.appointmentService
      .editService(this.serviceDetails.id, payload)
      .subscribe({
        next: (data) => {
          this.getServices();
          this.messageService.add({
            severity: 'success',
            summary: 'عملية ناجحة',
            detail: 'تم تعديل الخدمة بنجاح',
          });
          console.log('Sent Data:', payload);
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

  resetFormOnClose() {
    this.serviceForm.reset();
    this.weekDays.clear();
    this.weekDays.push(this.createSchedule());
  }
}
