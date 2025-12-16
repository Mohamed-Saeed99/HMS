import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class AdmissionService {
  baseUrl = environment.baseUrl;

  constructor(private http: HttpClient) {}

  getAdmissions(
    searchTerm: string,
    pageNumber: number,
    pageSize: number,
    sortBy = 'Id',
    sortDescending = 'true'
  ) {
    return this.http.get(
      this.baseUrl +
        `admissions?PageNumber=${pageNumber}&PageSize=${pageSize}&SortBy=${sortBy}&SortDescending=${sortDescending}&SearchTerm=${searchTerm}`
    );
  }

  getAdmissionById(id: number): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}Admissions/${id}`);
  }

  addAdmission(request: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}Admissions`, request);
  }

  updateAdmission(id: number, request: any): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}Admissions/${id}`, request);
  }

  updateStatus(id: number, request: any) {
    return this.http.put<any>(
      `${this.baseUrl}admissions/${id}/status`,
      request
    );
  }

  assignDoctor(id: number, request: any) {
    return this.http.put<any>(
      `${this.baseUrl}admissions/${id}/assign-doctor`,
      request
    );
  }

  addServiceToAddmisssion(id: number, request: any) {
    return this.http.post<any>(
      `${this.baseUrl}admissions/${id}/services`,
      request
    );
  }

  dischargeAddmission(id: number, request: any) {
    return this.http.post<any>(
      `${this.baseUrl}admissions/${id}/discharge`,
      request
    );
  }

  deleteAdmission(id: number): Observable<any> {
    return this.http.delete<any>(`${this.baseUrl}Admissions/${id}`);
  }

  // getPatientAdmissions(patientId: number): Observable<any> {
  //   return this.http.get<any>(`${this.baseUrl}Admissions/patient/${patientId}`);
  // }

  // getPatientById(id: number): Observable<any> {
  //   return this.http.get<any>(`${this.baseUrl}Patients/${id}`);
  // }

  getRooms(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}Rooms`);
  }

  getBeds(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}Beds`);
  }

  getMedicalHistory(id: number) {
    return this.http.get(`${this.baseUrl}Patients/${id}/medical-timeline`);
  }

  getCounts(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}patients/summary`);
  }

  addDepartment(department: any) {
    return this.http.post(this.baseUrl + 'Departments', department);
  }
  getDepartments() {
    return this.http.get<any>(`${this.baseUrl}departments`);
  }
  getDepartmentsById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Departments/${id}`);
  }
  updateDepartment(id: number, department: any) {
    return this.http.put(this.baseUrl + 'Departments/' + id, department);
  }
  deleteDepartment(id: number) {
    return this.http.delete<any>(this.baseUrl + 'Departments/' + id);
  }
  getWards() {
    return this.http.get<any>(`${this.baseUrl}Wards`);
  }
}
