import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { PagingFilterModel } from '../../Models/Generics/PagingFilterModel';
import { PagedResponseModel } from '../../Models/Generics/PagedResponseModel';
import { EmployeePenaltyModel } from '../../Models/HMS/Staff/EmployeePenaltyModel';
import { EmployeeContractModel } from '../../Models/HMS/Staff/EmployeeContractModel';
import { FormDropdownModel } from '../../Models/Generics/FormDropdownModel';
import { EmployeeVacationModel } from '../../Models/HMS/Staff/EmployeeVacationModel';
import { GeneralSelectorModel } from '../../Models/Generics/GeneralSelectorModel';
import { EmployeeAdvanceModel } from '../../Models/HMS/Staff/EmployeeAdvanceModel';
import { EmployeeSalarySummaryModel } from '../../Models/HMS/Staff/EmployeeSalarySummaryModel';
import { ErrorResponseModel } from '../../Models/Generics/ErrorResponseModel';
import { catchError, Observable, of } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class StaffService {
  baseUrl = environment.baseUrl;
  constructor(private http: HttpClient) {}
  getStaff() {
    return this.http.get<any>(`${this.baseUrl}Staff`);
  }
  getAllStaff(
    pagingFilter: PagingFilterModel,
    status?: string,
    fromDate?: string,
    toDate?: string,
  ) {
    const url = `${this.baseUrl}Staff`;

    let params: any = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchText: pagingFilter.searchText || '',
      FilterList: JSON.stringify(pagingFilter.filterList || []),
    };

    if (status) params.Status = status;
    if (fromDate) params.FromDate = fromDate;
    if (toDate) params.ToDate = toDate;

    console.log('Calling API URL:', url, params);

    return this.http.get<any>(url, { params });
  }

  getCounts() {
    let params = new HttpParams()
      .set('CurrentPage', '1')
      .set('PageSize', '16')
      .set(
        'FilterList',
        JSON.stringify([
          {
            categoryName: 'string',
            itemId: 'string',
            itemKey: 'string',
            itemValue: 'string',
            isChecked: true,
            fromDate: '2025-05-01T21:50:30.220Z',
            toDate: '2025-05-01T21:50:30.220Z',
            filterType: 'string',
            isVisible: true,
            filterItems: ['string'],
            displayOrder: 0,
          },
        ]),
      );

    return this.http.get<any>(`${this.baseUrl}Staff/counts`, { params });
  }
  getStaffById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Staff/${id}`);
  }
  addStaff(staff: any) {
    return this.http.post<any>(`${this.baseUrl}Staff`, staff);
  }
  updateStaff(id: number, staff: any) {
    return this.http.put<any>(`${this.baseUrl}Staff/${id}`, staff);
  }
  deleteStaff(id: number) {
    return this.http.delete<any>(`${this.baseUrl}Staff/${id}`);
  }

  updateInActiveStaffStatus(id: number, status: string) {
    return this.http.put<any>(`${this.baseUrl}Staff/inActive/${id}`, {
      status,
    });
  }

  updateOnLeaveStaffStatus(id: number, status: string) {
    return this.http.put<any>(`${this.baseUrl}Staff/onLeave/${id}`, { status });
  }

  updateSuspendedStaffStatus(id: number, status: string) {
    return this.http.put<any>(`${this.baseUrl}Staff/suspended/${id}`, {
      status,
    });
  }
  updateActiveStaffStatus(id: number, status: string) {
    return this.http.put<any>(`${this.baseUrl}Staff/active/${id}`, { status });
  }

  //
  getAllUsers() {
    return this.http.get<any>(`${this.baseUrl}Staff/users`);
  }

  getUserFeatures(userId: string) {
    return this.http.get<string[]>(
      `${this.baseUrl}Staff/users/${userId}/features`,
    );
  }

  addFeatures(userId: string, features: string[]) {
    return this.http.put(
      `${this.baseUrl}Staff/users/${userId}/features`,
      features,
    );
  }

  // ===========================================================================
  getDoctors(
    searchTerm: string,
    pageNumber: number,
    pageSize: number,
    sortBy = 'Id',
    sortDescending = 'true',
  ) {
    return this.http.get(
      this.baseUrl +
        `doctors?PageNumber=${pageNumber}&PageSize=${pageSize}&SortBy=${sortBy}&SortDescending=${sortDescending}&SearchTerm=${searchTerm}`,
    );
  }

  getDoctorById(id: any) {
    return this.http.get<any>(`${this.baseUrl}doctors/${id}`);
  }
  postDoctor(doctor: any) {
    return this.http.post<any>(`${this.baseUrl}doctors`, doctor);
  }
  putDoctor(doctor: any, id: number) {
    return this.http.put<any>(`${this.baseUrl}doctors/${id}`, doctor);
  }
  deleteDoctor(id: number) {
    return this.http.delete<any>(`${this.baseUrl}doctors/${id}`);
  }
  getDoctorsCount() {
    return this.http.get<PagedResponseModel<any>>(
      `${this.baseUrl}doctors/counts`,
    );
  }
  getFinancialSummaryForDoctor(doctorId: number, from: any, to: any) {
    return this.http.get<any>(
      `${this.baseUrl}doctors/${doctorId}/financial-summary?from=${from}&to=${to}`,
    );
  }
  // ===========================================================================
  getJobTypes(
    searchText: string,
    currentPage: number,
    pageSize: number,
    filterList: any[] = [],
  ) {
    let params = new HttpParams()
      .set('SearchText', searchText.toString())
      .set('CurrentPage', currentPage.toString())
      .set('PageSize', pageSize.toString())
      .set('FilterList', JSON.stringify(filterList));
    return this.http.get<any>(`${this.baseUrl}JobTypes`, { params });
  }
  getJobTypeById(id: number) {
    return this.http.get<any>(`${this.baseUrl}JobTypes/${id}`);
  }
  addJobType(jobType: any) {
    return this.http.post<any>(`${this.baseUrl}JobTypes`, jobType);
  }
  updateJobType(id: number, jobType: any) {
    return this.http.put<any>(`${this.baseUrl}JobTypes/${id}`, jobType);
  }
  deleteJobType(id: number) {
    return this.http.delete<any>(`${this.baseUrl}JobTypes/${id}`);
  }
  //
  getJobTitles(
    searchText: string = '',
    currentPage: number = 1,
    pageSize: number = 10,
    filterList: any[] = [],
  ) {
    const params = new HttpParams()
      .set('searchTerm', searchText ?? '')
      .set('currentPage', currentPage.toString())
      .set('pageSize', pageSize.toString())
      .set('filterList', JSON.stringify(filterList || []));

    return this.http.get<any>(`${this.baseUrl}JobTitles`, { params });
  }

  getJobTitleById(id: number) {
    return this.http.get<any>(`${this.baseUrl}JobTitles/${id}`);
  }
  addJobTitle(jobTitle: any) {
    return this.http.post<any>(`${this.baseUrl}JobTitles`, jobTitle);
  }
  updateJobTitle(id: number, jobTitle: any) {
    return this.http.put<any>(`${this.baseUrl}JobTitles/${id}`, jobTitle);
  }
  deleteJobTitle(id: number) {
    return this.http.delete<any>(`${this.baseUrl}JobTitles/${id}`);
  }
  //
  getJobLevels(
    searchText: string = '',
    currentPage: number = 1,
    pageSize: number = 10,
    filterList: any[] = [],
  ) {
    const params = new HttpParams()
      .set('searchTerm', searchText ?? '')
      .set('currentPage', currentPage.toString())
      .set('pageSize', pageSize.toString())
      .set('filterList', JSON.stringify(filterList || []));

    return this.http.get<any>(`${this.baseUrl}JobLevels`, { params });
  }

  getJobLevelById(id: number) {
    return this.http.get<any>(`${this.baseUrl}JobLevels/${id}`);
  }
  addJobLevel(jobLevel: any) {
    return this.http.post<any>(`${this.baseUrl}JobLevels`, jobLevel);
  }
  updateJobLevel(id: number, jobLevel: any) {
    return this.http.put<any>(`${this.baseUrl}JobLevels/${id}`, jobLevel);
  }
  deleteJobLevel(id: number) {
    return this.http.delete<any>(`${this.baseUrl}JobLevels/${id}`);
  }
  //
  getJobDepartment(
    searchText: string = '',
    currentPage: number = 1,
    pageSize: number = 10,
    filterList: any[] = [],
  ) {
    let params = new HttpParams()
      .set('searchTerm', searchText ?? '')
      .set('currentPage', currentPage.toString())
      .set('pageSize', pageSize.toString())
      .set('filterList', JSON.stringify(filterList || []));

    return this.http.get<any>(`${this.baseUrl}JobDepartments`, { params });
  }

  getJobDepartmentById(id: number) {
    return this.http.get<any>(`${this.baseUrl}JobDepartments/${id}`);
  }
  addJobDepartment(jobDepartment: any) {
    return this.http.post<any>(`${this.baseUrl}JobDepartments`, jobDepartment);
  }
  updateJobDeprtment(id: number, jobDepartment: any) {
    return this.http.put<any>(
      `${this.baseUrl}JobDepartments/${id}`,
      jobDepartment,
    );
  }
  deleteJobDepartment(id: number) {
    return this.http.delete<any>(`${this.baseUrl}JobDepartments/${id}`);
  }

  // ================================= Penalty ==========================================

  getAllPenalties(
    searchText: string = '',
    pageNumber: number = 1,
    pageSize: number = 10,
    filterList: any[] = [],
  ) {
    const url = `${this.baseUrl}Punishment`;

    let params = new HttpParams()
      .set('SearchText', searchText || '')
      .set('PageNumber', pageNumber.toString())
      .set('PageSize', pageSize.toString())
      .set('FilterList', JSON.stringify(filterList));

    console.log('Calling API URL:', url, params.toString());

    return this.http.get<any>(url, { params });
  }

  GetPenaltiesByEmployeeId(employeeId, model: PagingFilterModel) {
    return this.http.post<PagedResponseModel<EmployeePenaltyModel[]>>(
      this.baseUrl +
        'Penalty/GetPenaltiesByEmployeeId?EmployeeId=' +
        employeeId,
      model,
    );
  }

  GetEmployeeContractDetails(EmployeeId: number) {
    return this.http.get<EmployeeContractModel>(
      this.baseUrl +
        'Penalty/GetEmployeeContractDetails?EmployeeId=' +
        EmployeeId,
    );
  }

  // AddNewEmployeePenalty(employeeId: number, model: EmployeePenaltyModel) {
  //   return this.http.post<any>(
  //     this.baseUrl + 'Penalty/AddNewEmployeePenalty?EmployeeId=' + employeeId,
  //     model
  //   );
  // }
  AddNewEmployeePenalty(employeeId: number, model: any) {
    return this.http.post<any>(this.baseUrl + 'Punishment', model);
  }

  EditEmployeePenalty(penaltyId: number, model: any) {
    return this.http.put(`${this.baseUrl}Punishment/${penaltyId}`, model);
  }

  GetPenaltyTypesSelector() {
    return this.http.get<FormDropdownModel[]>(
      this.baseUrl + 'Penalty/GetPenaltyTypesSelector',
    );
  }

  GetActiveEmployeesSelector() {
    return this.http.get<FormDropdownModel[]>(
      this.baseUrl + 'Penalty/GetActiveEmployeesSelector',
    );
  }

  DeleteEmployeePenalty(PenaltyId: number) {
    return this.http.delete<any>(`${this.baseUrl}Punishment/${PenaltyId}`);
  }

  // ================================= Vacation ==========================================
  getAllEmployeeVacations(
    model: any,
  ): Observable<PagedResponseModel<EmployeeVacationModel[]>> {
    return this.http.post<PagedResponseModel<EmployeeVacationModel[]>>(
      `${this.baseUrl}Vacation/GetAllEmployeeVacationsData`,
      model,
    );
  }

  GetVacationsByEmployeeId(employeeId, model: PagingFilterModel) {
    return this.http.post<any>(
      this.baseUrl +
        'Vacation/GetVacationsByEmployeeId?EmployeeId=' +
        employeeId,
      model,
    );
  }

  AddNewEmployeeVacation(employeeId: number, model: EmployeeVacationModel) {
    return this.http.post<any>(
      this.baseUrl + 'Vacation/AddNewEmployeeVacation?EmployeeId=' + employeeId,
      model,
    );
  }

  EditEmployeeVacation(employeeId: number, model: EmployeeVacationModel) {
    return this.http.post<any>(
      this.baseUrl + 'Vacation/EditEmployeeVacation?EmployeeId=' + employeeId,
      model,
    );
  }

  GetVacationTypesSelector() {
    return this.http.get<GeneralSelectorModel[]>(
      this.baseUrl + 'Vacation/GetVacationTypes',
    );
  }

  DeleteVacation(VacationId: number) {
    return this.http.get<any>(
      this.baseUrl + 'Vacation/DeleteVacation?VacationId=' + VacationId,
    );
  }

  // ================================= Advances ==========================================

  GetAdvancesByEmployeeId(employeeId, model: PagingFilterModel) {
    return this.http.post<PagedResponseModel<EmployeeAdvanceModel[]>>(
      this.baseUrl +
        'EmployeeAdvances/GetAdvancesByEmployeeId?EmployeeId=' +
        employeeId,
      model,
    );
  }

  AddNewEmployeeAdvance(employeeId: number, model: EmployeeAdvanceModel) {
    return this.http.post<any>(
      this.baseUrl +
        'EmployeeAdvances/AddNewEmployeeAdvance?EmployeeId=' +
        employeeId,
      model,
    );
  }

  EditEmployeeAdvance(employeeId: number, model: EmployeeAdvanceModel) {
    return this.http.post<any>(
      this.baseUrl +
        'EmployeeAdvances/EditEmployeeAdvance?EmployeeId=' +
        employeeId,
      model,
    );
  }

  DeleteEmployeeAdvance(employeeAdvanceId: number) {
    return this.http.get<any>(
      this.baseUrl +
        'EmployeeAdvances/DeleteEmployeeAdvance?EmployeeAdvanceId=' +
        employeeAdvanceId,
    );
  }

  ApproveEmployeeAdvance(
    employeeAdvanceId: number,
    isApproved: boolean = true,
  ) {
    return this.http.get<any>(
      this.baseUrl +
        `EmployeeAdvances/ApproveEmployeeAdvance?EmployeeAdvanceId=${employeeAdvanceId}&IsApproved=${isApproved}`,
    );
  }

  GetAdvanceTypesSelector() {
    return this.http.get<FormDropdownModel[]>(
      this.baseUrl + 'EmployeeAdvances/GetAdvanceTypesSelector',
    );
  }

  GetEmployeeSalarySummary(
    year: number,
    month: number,
    model: PagingFilterModel,
  ) {
    year = year ?? new Date().getFullYear();
    month = month ?? new Date().getMonth() + 1;
    return this.http.post<PagedResponseModel<EmployeeSalarySummaryModel[]>>(
      this.baseUrl +
        'Attendance/GetEmployeeSalarySummary?Year=' +
        year +
        '&Month=' +
        month,
      model,
    );
  }

  // ================================= Attendance ==========================================

  // AddAttendaceSalaries(Model: any) {
  //   return this.http.post<any>(
  //     this.baseUrl + 'Attendance/AddAttendaceSalaries',
  //     Model
  //   );
  // }

  // GetAllAttendanceSalaries(filter: PagingFilterModel) {
  //   return this.http.post<any>(
  //     this.baseUrl + 'Attendance/GetAllAttendanceSalaries',
  //     filter
  //   );
  // }
  importCsv(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http
      .post(`${this.baseUrl}Attendance/import-csv`, formData)
      .pipe(
        catchError((err) => {
          console.error('Error importing CSV', err);
          return of({ message: 'حدث خطأ أثناء استيراد CSV' });
        }),
      );
  }

  importExcel(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http
      .post(`${this.baseUrl}Attendance/import-excel`, formData)
      .pipe(
        catchError((err) => {
          console.error('Error importing Excel', err);
          return of({ message: 'حدث خطأ أثناء استيراد Excel' });
        }),
      );
  }
  getAttendance(params: any = {}): Observable<any> {
    return this.http.get(`${this.baseUrl}Attendance`, { params }).pipe(
      catchError((err) => {
        console.error('Error fetching attendance', err);
        return of({ result: [] });
      }),
    );
  }

  getAttendanceById(id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}Attendance/${id}`).pipe(
      catchError((err) => {
        console.error(`Error fetching attendance ${id}`, err);
        return of({ message: 'حدث خطأ أثناء جلب الحضور' });
      }),
    );
  }

  addAttendance(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}Attendance`, data).pipe(
      catchError((err) => {
        console.error('Error adding attendance', err);
        return of({ message: 'حدث خطأ أثناء إضافة الحضور' });
      }),
    );
  }

  updateAttendance(id: number, data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}Attendance/${id}`, data).pipe(
      catchError((err) => {
        console.error(`Error updating attendance ${id}`, err);
        return of({ message: 'حدث خطأ أثناء تعديل الحضور' });
      }),
    );
  }

  deleteAttendance(id: number): Observable<any> {
    const url = `${this.baseUrl}Attendance/${id}`;
    return this.http.delete<any>(url).pipe(
      catchError((err) => {
        console.error(`Error deleting attendance with ID ${id}`, err);
        return of({ message: 'حدث خطأ أثناء حذف الحضور' });
      }),
    );
  }

  approveAttendance(data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}Attendance/approve`, data).pipe(
      catchError((err) => {
        console.error('Error approving attendance', err);
        return of({ message: 'حدث خطأ أثناء اعتماد الحضور' });
      }),
    );
  }

  // رفع ملف Excel وعرض الـ Preview
  previewExcel(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('File', file);

    return this.http
      .post(`${this.baseUrl}Attendance/preview-excel`, formData)
      .pipe(
        catchError((err) => {
          console.error('Error previewing Excel', err);
          return of({ result: [], message: 'حدث خطأ أثناء عرض المعاينة' });
        }),
      );
  }

  // حفظ البيانات بعد المعاينة
  saveImportedAttendances(attendances: any[]): Observable<any> {
    return this.http
      .post(`${this.baseUrl}Attendance/save-imported`, attendances)
      .pipe(
        catchError((err) => {
          console.error('Error saving imported attendances', err);
          return of({ message: 'حدث خطأ أثناء حفظ بيانات الحضور' });
        }),
      );
  }

  // ================================= Branches ============================================

  GetBranches(filter: PagingFilterModel) {
    return this.http.post<any>(
      this.baseUrl + 'Branches/GetAllBranches',
      filter,
    );
  }

  // ================================= StaffSalaries ============================================

  CalculateStaffSalaries(Date: any) {
    return this.http.get<any>(
      this.baseUrl + 'StaffSalaries/CalculateStaffSalaries?Date=' + Date,
    );
  }

  AddStaffSalaries(Salaries: any) {
    return this.http.post<ErrorResponseModel<any>>(
      this.baseUrl + 'StaffSalaries/AddStaffSalaries',
      Salaries,
    );
  }

  GetAllStaffSalaries(filter: PagingFilterModel) {
    return this.http.post<any>(
      this.baseUrl + 'StaffSalaries/GetAllStaffSalaries',
      filter,
    );
  }
}
