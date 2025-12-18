import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class DashboardService {
  baseUrl = environment.baseUrl;
  constructor(private http: HttpClient) {}
  getOverview(month: string) {
    return this.http.get<any>(
      `${this.baseUrl}dashboard/overview?month=${month}`
    );
  }

  // getTopDoctors(month:string):Observable<any>{
  //   return this.http.get<any>(`${this.baseUrl}Dashboard/topDoctors?month=${month}`);
  // }
  // getMedicalServices(){
  //   return this.http.get<any>(`${this.baseUrl}Dashboard/medicalServices`);
  // }
}
