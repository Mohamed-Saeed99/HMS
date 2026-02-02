import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { PagedResponseModel } from '../../Models/Generics/PagedResponseModel';
import { PagingFilterModel } from '../../Models/Generics/PagingFilterModel';

@Injectable({
  providedIn: 'root',
})
export class EmergencyService {
  baseUrl = environment.baseUrl;

  constructor(private http: HttpClient) { }
  getEmergencyApps(pagingFilter: PagingFilterModel) {
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };

    console.log('Calling API URL:', this.baseUrl + 'emergency/active', params);

    return this.http.get<PagedResponseModel<any>>(this.baseUrl + 'emergency/active', { params });
  }


  getEmergencyById(id: number) {
    return this.http.get<any>(`${this.baseUrl}emergency/${id}`);
  }

  addEmergency(request: any) {
    return this.http.post<any>(`${this.baseUrl}emergency`, request);
  }

  addTriageToEmergency(id: number, request: any) {
    return this.http.post<any>(
      `${this.baseUrl}emergency/${id}/triage`,
      request
    );
  }

  assignDoctorToEmergency(id: number, request: any) {
    return this.http.post<any>(
      `${this.baseUrl}emergency/${id}/assign-doctor`,
      request
    );
  }

  updateStatus(id: number, request: any) {
    return this.http.put<any>(`${this.baseUrl}emergency/${id}/status`, request);
  }

  getSummary() {
    return this.http.get<any>(`${this.baseUrl}emergency/summary`);
  }
}
