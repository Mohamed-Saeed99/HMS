import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { InsuranceCompany } from '../../Models/HMS/insurance';
import { Observable } from 'rxjs';
import { ErrorResponseModel } from '../../Models/Generics/ErrorResponseModel';

@Injectable({
  providedIn: 'root'
})
export class InsuranceService {
  baseUrl = environment.baseUrl;
  constructor(private http: HttpClient) { }
  getAllInsurances(): Observable<ErrorResponseModel<InsuranceCompany[]>> {
    return this.http.get<ErrorResponseModel<InsuranceCompany[]>>(`${this.baseUrl}InsuranceCompanies`);
  }
  getInsuranceById(id: number): Observable<InsuranceCompany> {
    return this.http.get<InsuranceCompany>(`${this.baseUrl}InsuranceCompanies/${id}`);
  }
  addInsurance(insurance: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}InsuranceCompanies`, insurance);
  }

  updateInsurance(insuranceId, insurance: InsuranceCompany): Observable<InsuranceCompany> {
    return this.http.put<InsuranceCompany>(`${this.baseUrl}InsuranceCompanies/${insuranceId}`, insurance);
  }
  deleteInsurance(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}InsuranceCompanies/${id}`);
  }
}
