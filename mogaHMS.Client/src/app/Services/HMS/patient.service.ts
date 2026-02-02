import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { PagingFilterModel } from '../../Models/Generics/PagingFilterModel';
import { Observable } from 'rxjs';
import { PagedResponseModel } from '../../Models/Generics/PagedResponseModel';

@Injectable({
  providedIn: 'root',
})
export class PatientService {
  baseUrl: string = environment.baseUrl;

  constructor(private http: HttpClient) { }

  getPatients(
    searchTerm: string,
    pageNumber: number,
    pageSize: number,
    sortBy = 'Id',
    sortDescending = 'true'
  ) {
    const url = `${this.baseUrl}Patients`;
    const params = {
      PageNumber: pageNumber.toString(),
      PageSize: pageSize.toString(),
      SortBy: sortBy,
      SortDescending: sortDescending,
      SearchTerm: searchTerm || ''
    };
    console.log('Calling API URL:', url, params);
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }


  getPatientById(id: number) {
    return this.http.get<any>(this.baseUrl + 'Patients/' + id);
  }

  getPatientByPhone(number: any) {
    return this.http.get<any>(
      this.baseUrl + `Patients/by-phone?phone=${number}`
    );
  }

  updatePatient(id: number, patient: any) {
    return this.http.put<any>(this.baseUrl + 'Patients/' + id, patient);
  }

  getAdmissions(requestModel: any) {
    return this.http.post<any>(
      this.baseUrl + 'Patients/GetAdmissions',
      requestModel
    );
  }

  // getMedicalHistory(patientId: number) {
  //   return this.http.get<any>(this.baseUrl + `Patients/GetMedicalHistory/${patientId}`);
  // }
  // getMedicalHistory(id: number) {
  //   return this.http.get(`${this.baseUrl}Patients/medical-history/${id}`);
  // }

  getMedicalHistory(id: number) {
    return this.http.get(`${this.baseUrl}Patients/${id}/medical-timeline`);
  }

  addMedicalHistory(model: any) {
    return this.http.post<any>(
      this.baseUrl + 'Patients/AddMedicalHistory',
      model
    );
  }

  changePatientStatus(patientId: number, newStatus: string, notes?: string) {
    return this.http.put<any>(`${this.baseUrl}Patients/status/${patientId}`, {
      newStatus,
      notes,
    });
  }

  getPatientCounts() {
    return this.http.get<any>(this.baseUrl + 'Patients/GetCounts');
  }

  getAdmissionHistory(patientId: number) {
    return this.http.get<any>(
      this.baseUrl + `Patients/GetAdmissionHistory/${patientId}`
    );
  }

  getPatientAccount(patientId: number) {
    return this.http.get<any>(
      this.baseUrl + `Patients/GetPatientAccount/${patientId}`
    );
  }

  getCounts(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}patients/summary`);
  }
}
