import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class EmergencyService {
  baseUrl = environment.baseUrl;

  constructor(private http: HttpClient) {}
  getEmergencyApps() {
    return this.http.get<any>(`${this.baseUrl}emergency/active`);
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
